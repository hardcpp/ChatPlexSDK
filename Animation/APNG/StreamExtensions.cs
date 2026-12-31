using System;
using System.IO;

namespace CP_SDK.Animation.APNG
{
    internal static class StreamExtensions
    {
        #region Read

        public static byte[] ReadBytes(this Stream ms, int count)
        {
            byte[] buffer = new byte[count];

            if (ms.Read(buffer, 0, count) != count)
                throw new Exception("End reached.");

            return buffer;
        }

        public static int ReadInt32(this Stream ms) => BitConverter.ToInt32(ms.ReadBytes(4), 0);

        public static ushort ReadUInt16(this Stream ms) => BitConverter.ToUInt16(ms.ReadBytes(2), 0);

        public static uint ReadUInt32(this Stream ms) => BitConverter.ToUInt32(ms.ReadBytes(4), 0);

        #endregion Read

        #region Write

        public static void WriteBytes(this Stream ms, byte[] value) => ms.Write(value, 0, value.Length);

        public static void WriteUInt32(this Stream ms, uint value) => ms.Write(BitConverter.GetBytes(value), 0, 4);

        #endregion Write
    }
}
