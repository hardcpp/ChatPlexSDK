using System;
using System.IO;
using CP_SDK.Config;
using Newtonsoft.Json;

namespace CP_SDK.OBS
{
    /// <summary>
    /// OBS Settings config
    /// </summary>
    public class OBSModSettings : JsonConfig<OBSModSettings>
    {
        [JsonProperty] internal bool   Enabled;
        [JsonProperty] internal string Server   = "127.0.0.1:4455";
        [JsonProperty] internal string Password = "";

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Get relative config path
        /// </summary>
        /// <returns></returns>
        public override string GetRelativePath()
            => "OBSModSettings";

        /// <summary>
        /// Get full config path
        /// </summary>
        /// <returns></returns>
        public override string GetFullPath()
            => Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                         ".ChatPlex", $"{GetRelativePath()}.json"));
    }
}
