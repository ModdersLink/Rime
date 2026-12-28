using RimeLib.Frostbite;
using RimeLib.IO;

namespace RimeLib.Content.Building
{
    /// <summary>An object to build from bytes in memory (a generated or patched partition, for instance).</summary>
    public class MemoryObject : IReadableObject
    {
        private readonly SpooledBytes m_Data;

        public MemoryObject(byte[] p_Data)
        {
            m_Data = new SpooledBytes(p_Data);
        }

        public RimeReader GetReader() => new(m_Data.Open());

        public long GetSize() => m_Data.Length;
    }
}
