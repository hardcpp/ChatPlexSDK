using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using CP_SDK.Unity;

namespace CP_SDK.VoiceAttack
{
    /// <summary>
    /// VoiceAttack service holder
    /// </summary>
    public class Service
    {
        /// <summary>
        /// Is the client running?
        /// </summary>
        private static bool m_Running = true;

        /// <summary>
        /// Client instance
        /// </summary>
        private static TcpClient m_Client;

        /// <summary>
        /// Client thread
        /// </summary>
        private static Thread m_Thread;

        /// <summary>
        /// Last ping time
        /// </summary>
        private static DateTime m_LastPing = DateTime.Now;

        /// <summary>
        /// Reference count
        /// </summary>
        private static int m_ReferenceCount;

        /// <summary>
        /// Lock object
        /// </summary>
        private static readonly object m_Object = new object();

        /// <summary>
        /// Receive header buffer
        /// </summary>
        private static readonly byte[] m_ReceiveHeaderBuffer = new byte[sizeof(uint)];

        /// <summary>
        /// Receive data buffer
        /// </summary>
        private static readonly byte[] m_ReceiveDataBuffer = new byte[4096];

        /// <summary>
        /// Send buffer
        /// </summary>
        private static readonly byte[] m_SendBuffer = new byte[sizeof(uint) + 4096];

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// On command executed (GUID, Name)
        /// </summary>
        public static event Action<string, string> OnCommandExecuted;

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Acquire
        /// </summary>
        public static void Acquire()
        {
            lock (m_Object)
            {
                if (m_ReferenceCount == 0)
                    Create();

                m_ReferenceCount++;
            }
        }

        /// <summary>
        /// Release
        /// </summary>
        /// <param name="p_OnExit">Should release all instances</param>
        public static void Release(bool p_OnExit = false)
        {
            lock (m_Object)
            {
                if (p_OnExit)
                {
                    Destroy();
                    m_ReferenceCount = 0;
                }
                else
                    m_ReferenceCount--;

                if (m_ReferenceCount < 0) m_ReferenceCount = 0;
            }
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Create
        /// </summary>
        private static void Create()
        {
            if (m_Client != null)
                return;

            m_Client                = new TcpClient();
            m_Client.ReceiveTimeout = 2 * 1000;
            m_Client.SendTimeout    = 2 * 1000;

            m_Running = true;

            m_Thread = new Thread(ThreadFunction);
            m_Thread.Start();
        }

        /// <summary>
        /// Destroy
        /// </summary>
        private static void Destroy()
        {
            m_Running = false;

            if (m_Thread != null)
                m_Thread.Abort();

            m_Thread = null;

            if (m_Client == null)
                return;

            try
            {
                m_Client.Client.Close();
            }
            catch
            {
            }

            m_Client = null;
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Thread function
        /// </summary>
        private static void ThreadFunction()
        {
            var l_ReceivedMessages = new List<string>();
            while (m_Running)
            {
                try
                {
                    if (m_Client.Connected && (DateTime.Now - m_LastPing).TotalSeconds >= 30)
                    {
                        ChatPlexSDK.Logger.Info(
                            "[CP_SDK.VoiceAttack][Service.ThreadFunction] Lost connection(timeout) to " +
                            m_Client.Client.RemoteEndPoint);
                        m_Client.Close();
                        m_Client                = new TcpClient();
                        m_Client.ReceiveTimeout = 2 * 1000;
                        m_Client.SendTimeout    = 2 * 1000;
                    }

                    if (!m_Client.Connected)
                    {
                        m_Client.Connect("127.0.0.1", 48841);
                        ChatPlexSDK.Logger.Info("[CP_SDK.VoiceAttack][Service.ThreadFunction] Connected to " +
                                                m_Client.Client.RemoteEndPoint);
                        m_LastPing = DateTime.Now;
                    }
                    else
                    {
                        if (!ReadMessages(l_ReceivedMessages))
                        {
                            /// Disconnect on next tick
                            m_LastPing = DateTime.MinValue;
                        }
                        else
                        {
                            for (int l_I = 0; l_I < l_ReceivedMessages.Count; ++l_I)
                            {
                                string l_Message = l_ReceivedMessages[l_I];
                                if (l_Message == "ping")
                                {
                                    m_LastPing = DateTime.Now;
                                    SendMessage("pong");
                                }
                                else if (l_Message.StartsWith("command_completed;"))
                                {
                                    string l_RightPart   = l_Message.Substring("command_completed;".Length);
                                    string l_GUID        = l_RightPart.Substring(0, l_RightPart.IndexOf(';'));
                                    string l_CommandName = l_RightPart.Substring(l_RightPart.IndexOf(';') + 1);

                                    MTThreadInvoker.EnqueueOnThread(() => OnCommandExecuted?.Invoke(
                                                                        l_GUID, l_CommandName));
                                }
                            }
                        }
                    }

                    Thread.Sleep(100);
                }
                catch
                {
                    if (m_Client != null && !m_Client.Connected)
                    {
                        m_Client.Dispose();
                        m_Client                = new TcpClient();
                        m_Client.ReceiveTimeout = 2 * 1000;
                        m_Client.SendTimeout    = 2 * 1000;
                    }

                    Thread.Sleep(30 * 1000);
                }
            }
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Send message
        /// </summary>
        /// <param name="p_Message">Message</param>
        private static void SendMessage(string p_Message)
        {
            lock (m_SendBuffer)
            {
                try
                {
                    byte[] l_SizeBytes = BitConverter.GetBytes((uint)p_Message.Length);
                    Array.Copy(l_SizeBytes, m_SendBuffer, l_SizeBytes.Length);
                    int l_TotalSize = l_SizeBytes.Length +
                                      Encoding.UTF8.GetBytes(p_Message, 0, p_Message.Length, m_SendBuffer,
                                                             l_SizeBytes.Length);

                    m_Client.GetStream().Write(m_SendBuffer, 0, l_TotalSize);
                }
                catch
                {
                }
            }
        }

        /// <summary>
        /// Read messages
        /// </summary>
        /// <param name="p_Results">Out messages</param>
        /// <returns></returns>
        private static bool ReadMessages(List<string> p_Results)
        {
            lock (m_ReceiveHeaderBuffer)
            {
                p_Results.Clear();

                try
                {
                    while (m_Client.Available >= sizeof(uint))
                    {
                        m_Client.GetStream().Read(m_ReceiveHeaderBuffer, 0, m_ReceiveHeaderBuffer.Length);

                        uint l_SizeToRead = BitConverter.ToUInt32(m_ReceiveHeaderBuffer, 0);
                        if (l_SizeToRead > m_ReceiveDataBuffer.Length)
                            return false;

                        m_Client.GetStream().Read(m_ReceiveDataBuffer, 0, (int)l_SizeToRead);
                        p_Results.Add(Encoding.UTF8.GetString(m_ReceiveDataBuffer));
                    }
                }
                catch
                {
                    return false;
                }

                return true;
            }
        }
    }
}
