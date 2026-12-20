using System.IO;

namespace RimeLib.Frostbite
{
    public static class ReadableObjects
    {
        public static byte[] ReadAll(this IReadableObject p_Object)
        {
            using var s_Reader = p_Object.GetReader();
            using var s_Stream = new MemoryStream();
            s_Reader.CopyTo(s_Stream);
            return s_Stream.ToArray();
        }
    }
}
