using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
#if CP_SDK_UNITY
using UnityEngine.Networking;
#endif

namespace CP_SDK.Network
{
    /// <summary>
    /// Web Response class
    /// </summary>
    public sealed class WebResponse
    {
        private string m_BodyString;

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Result code
        /// </summary>
        public readonly HttpStatusCode StatusCode;

        /// <summary>
        /// Reason phrase
        /// </summary>
        public readonly string ReasonPhrase;

        /// <summary>
        /// Is success
        /// </summary>
        public readonly bool IsSuccessStatusCode;

        /// <summary>
        /// Should retry
        /// </summary>
        public readonly bool ShouldRetry;

        /// <summary>
        /// Response bytes
        /// </summary>
        public byte[] BodyBytes { get; private set; }

        /// <summary>
        /// Response string
        /// </summary>
        public string BodyString
        {
            get
            {
                if (m_BodyString == null)
                {
                    if (BodyBytes?.Length > 0)
                    {
                        byte[] l_Preamble = Encoding.UTF8.GetPreamble();
                        if (l_Preamble?.Length > 0 && BodyBytes.Length >= l_Preamble.Length &&
                            BodyBytes.Take(l_Preamble.Length).SequenceEqual(l_Preamble))
                            m_BodyString =
                                Encoding.UTF8.GetString(BodyBytes, l_Preamble.Length,
                                                        BodyBytes.Length - l_Preamble.Length);
                        else
                            m_BodyString = Encoding.UTF8.GetString(BodyBytes);
                    }
                    else
                        m_BodyString = string.Empty;
                }

                return m_BodyString;
            }
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="p_Response">Reply status</param>
        public WebResponse(HttpResponseMessage p_Response)
        {
            StatusCode          = p_Response.StatusCode;
            ReasonPhrase        = p_Response.ReasonPhrase;
            IsSuccessStatusCode = p_Response.IsSuccessStatusCode;
            ShouldRetry = IsSuccessStatusCode
                ? false
                : (int)p_Response.StatusCode < 400 || (int)p_Response.StatusCode >= 500;
        }

#if CP_SDK_UNITY
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="p_Request">Reply status</param>
        public WebResponse(UnityWebRequest p_Request)
        {
            StatusCode = (HttpStatusCode)p_Request.responseCode;
            ReasonPhrase = p_Request.error;
            IsSuccessStatusCode = !(p_Request.isHttpError || p_Request.isNetworkError);
            ShouldRetry = IsSuccessStatusCode ? false : p_Request.responseCode < 400 || p_Request.responseCode >= 500;

            BodyBytes = p_Request.downloadHandler.data;
        }
#endif

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Populate data
        /// </summary>
        /// <param name="p_BodyBytes">Body bytes</param>
        internal void Populate(byte[] p_BodyBytes)
            => BodyBytes = p_BodyBytes;

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Get JObject from serialized JSON
        /// </summary>
        /// <param name="p_JObject">Result object</param>
        /// <returns>True or false</returns>
        public bool TryAsJObject(out JObject p_JObject)
        {
            p_JObject = null;
            try
            {
                p_JObject = JObject.Parse(BodyString);
            }
            catch (Exception)
            {
                return false;
            }

            return p_JObject != null;
        }

        /// <summary>
        /// Get Object from serialized JSON
        /// </summary>
        /// <param name="p_JObject">Result object</param>
        /// <returns>True or false</returns>
        public bool TryGetObject<T>(out T p_JObject)
            where T : class, new()
        {
            p_JObject = null;
            try
            {
                p_JObject = JsonConvert.DeserializeObject<T>(BodyString);
            }
            catch (Exception)
            {
                return false;
            }

            return p_JObject != null;
        }
    }
}
