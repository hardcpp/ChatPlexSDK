#if CP_SDK_UNITY
using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace CP_SDK.Unity
{
    /// <summary>
    /// Thread task system
    /// </summary>
    public class MTThreadInvoker
    {
        /// <summary>
        /// Max queue size
        /// </summary>
        private const int MAX_QUEUE_SIZE = 1000;

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Queue class
        /// </summary>
        private class Queue
        {
            public readonly Action[] Data = new Action[MAX_QUEUE_SIZE];
            public          int      WritePos;
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Guards m_Queues, m_FrontQueue, m_Queued, m_RunCondition and m_UpdateThread.
        /// A dedicated lock object is required: locking on m_Queues itself breaks as soon
        /// as Destroy() replaces that array, splitting mutual exclusion between threads.
        /// </summary>
        private static readonly object m_Lock = new object();

        /// <summary>
        /// Run condition
        /// </summary>
        private static volatile bool m_RunCondition;

        /// <summary>
        /// Update thread
        /// </summary>
        private static Thread m_UpdateThread;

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

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Initialize
        /// </summary>
        internal static void Initialize()
        {
            lock (m_Lock)
            {
                if (m_UpdateThread != null)
                    return;

                m_RunCondition = true;

                m_UpdateThread              = new Thread(Update);
                m_UpdateThread.IsBackground = true;
                m_UpdateThread.Start();
            }
        }

        /// <summary>
        /// Stop
        /// </summary>
        internal static void Destroy()
        {
            Thread l_UpdateThread;

            lock (m_Lock)
            {
                if (m_UpdateThread == null)
                    return;

                m_RunCondition = false;
                l_UpdateThread = m_UpdateThread;

                /// Keep m_UpdateThread set until the worker has exited, so a
                /// concurrent Initialize() cannot start a second worker that
                /// Destroy() would then wipe out when resetting the queues.
                if (Thread.CurrentThread != l_UpdateThread)
                    m_UpdateThread = null;
            }

            /// Join outside the lock: a running action may still enqueue, and
            /// joining while holding m_Lock would deadlock against that enqueue.
            /// Skipped when called from the worker thread itself: Join() on the
            /// current thread would wait forever; the loop exits on its own.
            if (Thread.CurrentThread != l_UpdateThread)
                l_UpdateThread.Join();

            lock (m_Lock)
            {
                m_Queued       = false;
                m_FrontQueue   = 0;
                m_UpdateThread = null;

                /// Clear queues
                m_Queues = new Queue[2] { new Queue(), new Queue() };
            }
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Enqueue a new action
        /// </summary>
        /// <param name="p_Action">Action to enqueue</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void EnqueueOnThread(Action p_Action)
        {
            if (p_Action == null)
                return;

            bool l_Overflow = false;

            lock (m_Lock)
            {
                if (!m_RunCondition)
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
                ChatPlexSDK.Logger.Error(
                    "[CP_SDK.Unity][MTThreadInvoker.EnqueueOnThread] Too many actions pushed!");
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Thread update
        /// </summary>
        private static void Update()
        {
#if DEBUG
            ChatPlexSDK.Logger.Debug("[CP_SDK.Unity][MTThreadInvoker.Update] Worker started.");
#endif

            while (m_RunCondition)
            {
                if (!m_Queued)
                {
                    Thread.Sleep(10);
                    continue;
                }

                Queue l_Queue;
                int   l_Count;

                lock (m_Lock)
                {
                    /// Re-check under the lock: work may have been queued (and
                    /// m_Queued set) between the volatile check above and here,
                    /// or Destroy() may have stopped the thread in between.
                    if (!m_Queued || !m_RunCondition)
                        continue;

                    /// Swap the front queue and claim the previous one. Enqueues
                    /// from this point on go to the new front queue, so the
                    /// claimed queue's WritePos is stable and can be drained
                    /// without holding the lock.
                    l_Queue        = m_Queues[m_FrontQueue];
                    m_FrontQueue   = (m_FrontQueue + 1) & 1;
                    m_Queued       = false;
                    l_Count        = l_Queue.WritePos;
                    l_Queue.WritePos = 0;
                }

#if DEBUG
                ChatPlexSDK.Logger.Debug($"[CP_SDK.Unity][MTThreadInvoker.Update] Claiming {l_Count} actions.");
#endif

                for (int l_I = 0; l_I < l_Count; ++l_I)
                {
                    Action l_Action = l_Queue.Data[l_I];
                    l_Queue.Data[l_I] = null;

                    try
                    {
                        l_Action();
                    }
                    catch (Exception l_Exception)
                    {
                        ChatPlexSDK.Logger.Error("[CP_SDK.Unity][MTThreadInvoker.Update] Error:");
                        ChatPlexSDK.Logger.Error(l_Exception);
                    }
                }

#if DEBUG
                ChatPlexSDK.Logger.Debug("[CP_SDK.Unity][MTThreadInvoker.Update] Batch drained.");
#endif

                Thread.Sleep(10);
            }

#if DEBUG
            ChatPlexSDK.Logger.Debug("[CP_SDK.Unity][MTThreadInvoker.Update] Worker exiting.");
#endif
        }
    }
}
#endif
