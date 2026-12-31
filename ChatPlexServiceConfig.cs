using System;
using System.IO;
using CP_SDK.Config;
using Newtonsoft.Json;

namespace CP_SDK
{
    /// <summary>
    /// ChatPlex SDK config
    /// </summary>
    internal class ChatPlexServiceConfig : JsonConfig<ChatPlexServiceConfig>
    {
        [JsonProperty] internal string Token = "";

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Get relative config path
        /// </summary>
        /// <returns></returns>
        public override string GetRelativePath()
            => "ChatPlexService";

        public override string GetFullPath()
            => Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                         ".ChatPlex", $"{GetRelativePath()}.json"));

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// On config init
        /// </summary>
        /// <param name="p_OnCreation">On creation</param>
        protected override void OnInit(bool p_OnCreation)
        {
        }
    }
}
