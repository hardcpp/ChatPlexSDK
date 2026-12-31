#if CP_SDK_UNITY
using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CP_SDK.Unity
{
    /// <summary>
    /// MultiThreading coroutine starter
    /// </summary>
    public class MTCoroutineStarter : MonoBehaviour
    {
        /// <summary>
        /// Max queue size
        /// </summary>
        private const int MAX_QUEUE_SIZE = 1000;

        /// <summary>
        /// Self instance (singleton)
        /// </summary>
        private static MTCoroutineStarter m_Instance;

        /// <summary>
        /// Whether a living invoker exists. EnqueueFromThread() runs on background
        /// threads, so it must gate on this plain managed flag: checking
        /// `!m_Instance` touches a Unity native object off the main thread.
        /// </summary>
        private static volatile bool m_Active;

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Guards m_Queues, m_FrontQueue and m_Queued. A dedicated lock object
        /// is required: locking on m_Queues itself breaks as soon as Destroy()
        /// replaces that array.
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

        /// <summary>
        /// Start coroutine
        /// </summary>
        /// <param name="p_Coroutine"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Coroutine Start(IEnumerator p_Coroutine)
            => m_Instance.StartCoroutine(p_Coroutine);

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Unity GameObject update
        /// </summary>
        private void Update()
        {
            if (!m_Queued)
                return;

            Queue l_Queue;
            int   l_Count;

            lock (m_Lock)
            {
                /// Re-check under the lock: work may have been queued between
                /// the volatile check above and here.
                if (!m_Queued)
                    return;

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
            ChatPlexSDK.Logger.Debug($"[CP_SDK.Unity][MTCoroutineStarter.Update] Claiming {l_Count} coroutines.");
#endif

            for (int l_I = 0; l_I < l_Count; ++l_I)
            {
                IEnumerator l_Coroutine = l_Queue.Data[l_I];
                l_Queue.Data[l_I]       = null;

                try
                {
                    m_Instance.StartCoroutine(l_Coroutine);
                }
                catch (Exception l_Exception)
                {
                    ChatPlexSDK.Logger.Error(l_Exception);
                }
            }

#if DEBUG
            ChatPlexSDK.Logger.Debug("[CP_SDK.Unity][MTCoroutineStarter.Update] Batch drained.");
#endif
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
                m_Instance = new GameObject("[CP_SDK.Unity.MTCoroutineStarter]").AddComponent<MTCoroutineStarter>();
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
                m_Queues     = new Queue[2] { new Queue(), new Queue() };
                m_FrontQueue = 0;
                m_Queued     = false;
            }

            Destroy(m_Instance.gameObject);
            m_Instance = null;
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Enqueue a new coroutine from thread
        /// </summary>
        /// <param name="p_Coroutine">Coroutine to enqueue</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void EnqueueFromThread(IEnumerator p_Coroutine)
        {
            if (p_Coroutine == null)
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
                    l_Queue.Data[l_Queue.WritePos++] = p_Coroutine;
                    m_Queued                         = true;
                }
            }

            /// Log outside the lock: a blocking file write must not stall
            /// every other producer waiting on m_Lock.
            if (l_Overflow)
                ChatPlexSDK.Logger.Error("[CP_SDK.Unity][MTCoroutineStarter.Enqueue] Too many coroutines pushed!");
        }

        /// <summary>
        /// Stop coroutine
        /// </summary>
        /// <param name="p_Coroutine"></param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Stop(Coroutine p_Coroutine)
            => m_Instance.StopCoroutine(p_Coroutine);

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Queue class
        /// </summary>
        private class Queue
        {
            public readonly IEnumerator[] Data = new IEnumerator[MAX_QUEUE_SIZE];
            public          int           WritePos;
        }
    }
}
#endif
