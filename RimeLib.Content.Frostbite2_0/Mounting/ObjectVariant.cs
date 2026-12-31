using RimeLib.Content.Frostbite2_0.Frostbite.Chunks;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2_0.Mounting
{
    /// <summary>
    /// A mounted object whose blocks are not packed as Frostbite 2 packs them. Frostbite 2 content can only hold it
    /// unpacked and packed again.
    /// </summary>
    internal interface IPackedOtherwise {}

    internal class ObjectVariant : IObjectVariant
    {
        protected IReadableObjectWithHash m_Readable;
        protected string m_ContainedSuperbundle;
        protected string? m_ContainedBundle;

        public bool Cas => m_Readable is CatalogReadable or CasChunkEntry;

        public ObjectVariant(IReadableObjectWithHash p_Readable, string p_ContainedSuperbundle, string? p_ContainedBundle)
        {
            m_Readable = p_Readable;
            m_ContainedSuperbundle = p_ContainedSuperbundle;
            m_ContainedBundle = p_ContainedBundle;
        }

        public RimeReader GetReader()
        {
            return m_Readable.GetReader();
        }

        public IReadableObjectWithHash GetReadable()
        {
            return m_Readable;
        }

        public long GetSize()
        {
            return m_Readable.GetSize();
        }

        public string GetContainedSuperbundle()
        {
            return m_ContainedSuperbundle;
        }

        public string? GetContainedBundle()
        {
            return m_ContainedBundle;
        }

        public Sha1? GetSha1()
        {
            return m_Readable.GetSha1();
        }

        public Sha1? GetCompressedHash()
        {
            return m_Readable.GetCompressedHash();
        }
    }
}