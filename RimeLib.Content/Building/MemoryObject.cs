using System.IO;
using RimeLib.Frostbite;
using RimeLib.IO;

namespace RimeLib.Content.Building
{
    /// <summary>An object to build from bytes in memory (a generated or patched partition, for instance).</summary>
    public class MemoryObject : IReadableObject
    {
        private readonly byte[] m_Data;

        public MemoryObject(byte[] p_Data)
        {
            m_Data = p_Data;
        }

        public RimeReader GetReader() => new(new MemoryStream(m_Data, false));

        public long GetSize() => m_Data.Length;
    }
}
