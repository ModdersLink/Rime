using RimeLib.Frostbite;
using RimeLib.IO;

namespace RimeLib.Content.Building
{
    /// <summary>An object to build from bytes in memory (a generated or patched partition, for instance).</summary>
    public class MemoryObject : IReadableObject, IGameDerived
    {
        private readonly SpooledBytes m_Data;

        public MemoryObject(byte[] p_Data)
        {
            m_Data = new SpooledBytes(p_Data);
        }

        /// <summary>Set when the bytes were built from game data (see <see cref="IGameDerived"/>).</summary>
        public string? GameSource { get; init; }

        public RimeReader GetReader() => new(m_Data.Open());

        public long GetSize() => m_Data.Length;
    }
}
