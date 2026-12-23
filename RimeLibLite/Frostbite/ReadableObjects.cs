using System.IO;

namespace RimeLib.Frostbite
{
    public static class ReadableObjects
    {
        public static byte[] ReadAll(this IReadableObject p_Object)
        {
            using var s_Reader = p_Object.GetReader();
            // Into an array of its size: a stream that grows leaves several times the object behind.
            var s_Data = new byte[System.Math.Max(0, p_Object.GetSize())];
            var s_Read = s_Reader.ReadAtLeast(s_Data, s_Data.Length, false);
            if (s_Read < s_Data.Length)
                return s_Data[..s_Read];

            // The size some objects give is not that of all they read as.
            using var s_More = new MemoryStream();
            s_Reader.CopyTo(s_More);
            return s_More.Length == 0 ? s_Data : [.. s_Data, .. s_More.ToArray()];
        }
    }
}
