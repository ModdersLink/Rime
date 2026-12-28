using RimeLib.Content.Mounting;
using RimeLib.Frostbite.Core;

namespace RimeLib.Content.Building
{
    /// <summary>Partition bytes in memory, readable like a mounted partition of a bundle.</summary>
    public sealed class MemoryPartition : MemoryObject, IObjectVariant
    {
        private readonly string? m_Bundle;

        public MemoryPartition(byte[] p_Data, string? p_Bundle = null) : base(p_Data)
        {
            m_Bundle = p_Bundle;
        }

        public bool Cas => false;

        public Sha1? GetSha1() => null;

        public string GetContainedSuperbundle() => "";

        public string? GetContainedBundle() => m_Bundle;
    }
}
