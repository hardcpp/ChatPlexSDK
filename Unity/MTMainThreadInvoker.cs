#if CP_SDK_UNITY
using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace CP_SDK.Unity
{
    /// <summary>
    /// Main thread task system
    /// </summary>
    [DefaultExecutionOrder(30000)]
    public class MTMainThreadInvoker : MonoBehaviour
    {
        /// <summary>
        /// Max queue size
        /// </summary>
        private const int MAX_QUEUE_SIZE = 1000;

        /// <summary>
        /// Self instance (singleton)
        /// </summary>
        private static MTMainThreadInvoker m_Instance;

        /// <summary>
        /// Whether a living invoker exists. Enqueue() runs on background threads,
        /// so it must gate on this plain managed flag: checking `!m_Instance`
        /// touches a Unity native object off the main thread, which can block
        /// waiting for the main thread while holding m_Lock — deadlocking
        /// against Update() on the main thread.
        /// </summary>
        private static volatile bool m_Active;

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Maximum single frame task execution time
        /// </summary>
        private static readonly TimeSpan m_YieldAfterTime = TimeSpan.FromMilliseconds(.5);

        /// <summary>
        /// Stop watch instance
        /// </summary>
        private static readonly Stopwatch m_StopWatch = new Stopwatch();

        /// <summary>
        /// Guards m_Queues, m_FrontQueue, m_ProcessingQueue and m_Queued.
        /// A dedicated lock object is required: locking on m_Queues itself breaks as
        /// soon as Destroy() replaces that array, splitting mutual exclusion between
        /// threads (and letting Enqueue race with the reset below).
        /// </summary>
        private static readonly object m_Lock = new object();

        /// <summary>
        /// Queues instance
        /// </summary>
        private static Queue[] m_Queues = new Queue[2] { new Queue(), new Queue() };

        /// <summary>
        /// Have queued actions
        /// </summary>
        private static volatile bool m_Queued;

        /// <summary>
        /// Current front queue
        /// </summary>
        private static int m_FrontQueue;

        private static int m_ProcessingQueue = -1;

        /// <summary>
        /// Number of actions claimed in the current batch. Snapshotted under the
        /// lock at claim time so the drain loop terminates regardless of later
        /// enqueues or queue resets.
        /// </summary>
        private static int m_ProcessingCount;

        /// <summary>
        /// Main thread reference
        /// </summary>
        private static Thread _mainThread;

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// On component awake
        /// </summary>
        private void Awake() => _mainThread = Thread.CurrentThread;

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Unity GameObject update
        /// </summary>
        private void Update()
        {
            bool l_JustClaimed = false;

            if (m_ProcessingQueue == -1)
            {
                lock (m_Lock)
                {
                    if (!m_Queued)
                        return;

                    /// Swap the front queue and claim the previous one. Enqueues
                    /// from this point on go to the new front queue, so the
                    /// claimed queue is only written to by this thread.
                    m_ProcessingQueue = m_FrontQueue;
                    m_FrontQueue      = (m_FrontQueue + 1) & 1;
                    m_Queued          = false;

                    /// Snapshot the batch size now. The drain loop below must
                    /// not consult the live WritePos: any concurrent reset or
                    /// write would let it spin on stale state, and a yield
                    /// resumes exactly where the previous frame left off.
                    m_ProcessingCount = m_Queues[m_ProcessingQueue].WritePos;
                    l_JustClaimed     = true;
                }
            }

            Queue l_Queue = m_Queues[m_ProcessingQueue];

#if DEBUG
            if (l_JustClaimed)
                ChatPlexSDK.Logger.Debug($"[CP_SDK.Unity][MTMainThreadInvoker.Update] Claiming {m_ProcessingCount} actions.");
#endif

            m_StopWatch.Restart();

            while (l_Queue.ReadPos < m_ProcessingCount && m_StopWatch.Elapsed < m_YieldAfterTime)
            {
                Action l_Action = l_Queue.Data[l_Queue.ReadPos];
                l_Queue.Data[l_Queue.ReadPos++] = null;
                try
                {
                    l_Action();
                }
                catch (Exception l_Exception)
                {
                    ChatPlexSDK.Logger.Error("[CP_SDK.Unity][MTMainThreadInvoker.Update] Error:");
                    ChatPlexSDK.Logger.Error(l_Exception);
                }
            }

            if (l_Queue.ReadPos == m_ProcessingCount)
            {
#if DEBUG
                ChatPlexSDK.Logger.Debug("[CP_SDK.Unity][MTMainThreadInvoker.Update] Batch drained.");
#endif

                l_Queue.ReadPos   = 0;
                l_Queue.WritePos  = 0;
                m_ProcessingCount = 0;
                m_ProcessingQueue = -1;
            }
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Unity GameObject initialize
        /// </summary>
        internal static void Initialize()
        {
            if (m_Instance == null)
            {
                m_Instance = new GameObject("[CP_SDK.Unity.MTMainThreadInvoker]").AddComponent<MTMainThreadInvoker>();
                DontDestroyOnLoad(m_Instance.gameObject);
                m_Active = true;
            }
        }

        /// <summary>
        /// Stop
        /// </summary>
        internal static void Destroy()
        {
            if (!m_Instance)
                return;

            m_Active = false;

            lock (m_Lock)
            {
                /// Clear queues
                m_Queues          = new Queue[2] { new Queue(), new Queue() };
                m_FrontQueue      = 0;
                m_ProcessingQueue = -1;
                m_ProcessingCount = 0;
                m_Queued          = false;
            }

            Destroy(m_Instance.gameObject);
            m_Instance = null;
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Are we currently on the main thread?
        /// </summary>
        /// <returns></returns>
        public static bool IsMainThread()
            => _mainThread != null && ReferenceEquals(_mainThread, Thread.CurrentThread);

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Enqueue a new action
        /// </summary>
        /// <param name="p_Action">Action to enqueue</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Enqueue(Action p_Action)
        {
            if (p_Action == null)
                return;

            bool l_Overflow = false;

            lock (m_Lock)
            {
                /// Never queue work that no living invoker will ever drain.
                if (!m_Active)
                    return;

                Queue l_Queue = m_Queues[m_FrontQueue];
                if (l_Queue.WritePos >= MAX_QUEUE_SIZE)
                {
                    l_Overflow = true;
                }
                else
                {
                    l_Queue.Data[l_Queue.WritePos++] = p_Action;
                    m_Queued                         = true;
                }
            }

            /// Log outside the lock: a blocking file write must not stall
            /// every other producer waiting on m_Lock.
            if (l_Overflow)
                ChatPlexSDK.Logger.Error("[CP_SDK.Unity][MTMainThreadInvoker.Enqueue] Too many actions pushed!");
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Queue class
        /// </summary>
        private class Queue
        {
            public readonly Action[] Data = new Action[MAX_QUEUE_SIZE];
            public          int      ReadPos;
            public          int      WritePos;
        }
    }
}
#endif
