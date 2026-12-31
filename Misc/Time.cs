using System;
using System.Globalization;

namespace CP_SDK.Misc
{
    /// <summary>
    /// Time helper
    /// </summary>
    public static class Time
    {
        private static readonly DateTime s_UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        public static string[] MonthNames { get; } =
        {
            "January", "February", "March", "April", "May", "June", "July", "August", "September", "October",
            "November", "December"
        };

        public static string[] MonthNamesShort { get; } =
        {
            "Jan.", "Feb.", "Mar.", "Apr.", "May", "Jun.", "Jul.", "Aug.", "Sept.", "Oct.", "Nov.", "Dec."
        };

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Get UnixTimestamp
        /// </summary>
        /// <returns>Unix timestamp</returns>
        public static long UnixTimeNow()
            => (long)(DateTime.UtcNow - s_UnixEpoch).TotalSeconds;

        /// <summary>
        /// Get UnixTimestamp
        /// </summary>
        /// <returns>Unix timestamp</returns>
        public static long UnixTimeNowMS()
            => (long)(DateTime.UtcNow - s_UnixEpoch).TotalMilliseconds;

        /// <summary>
        /// Convert DateTime to UnixTimestamp
        /// </summary>
        /// <param name="p_DateTime">The DateTime to convert</param>
        /// <returns></returns>
        public static long ToUnixTime(DateTime p_DateTime)
            => (long)p_DateTime.ToUniversalTime().Subtract(s_UnixEpoch).TotalSeconds;

        /// <summary>
        /// Convert DateTime to UnixTimestamp
        /// </summary>
        /// <param name="p_DateTime">The DateTime to convert</param>
        /// <returns></returns>
        public static long ToUnixTimeMS(DateTime p_DateTime)
            => (long)p_DateTime.ToUniversalTime().Subtract(s_UnixEpoch).TotalMilliseconds;

        /// <summary>
        /// Convert UnixTimestamp to DateTime
        /// </summary>
        /// <param name="p_TimeStamp"></param>
        /// <returns></returns>
        public static DateTime FromUnixTime(long p_TimeStamp)
            => s_UnixEpoch.AddSeconds(p_TimeStamp).ToLocalTime();

        /// <summary>
        /// Convert UnixTimestamp to DateTime
        /// </summary>
        /// <param name="p_TimeStamp"></param>
        /// <returns></returns>
        public static DateTime FromUnixTimeMS(long p_TimeStamp)
            => s_UnixEpoch.AddMilliseconds(p_TimeStamp).ToLocalTime();

        /// <summary>
        /// Try parse international data
        /// </summary>
        /// <param name="p_Input"></param>
        /// <param name="p_Result"></param>
        /// <returns></returns>
        public static bool TryParseInternational(string p_Input, out DateTime p_Result)
            => DateTime.TryParse(p_Input, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out p_Result);
    }
}
