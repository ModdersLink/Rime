using RimeLib.Content.Frostbite2_0.Frostbite.Cas;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite.Core;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2_0.Mounting
{
    internal class CatalogReadable : IReadableObjectWithHash
    {
        protected Catalog m_Catalog;
        protected Sha1 m_Hash;
        protected bool m_Compressed;

        public CatalogReadable(Catalog p_Catalog, Sha1 p_Hash, bool p_Compressed)
        {
            m_Catalog = p_Catalog;
            m_Hash = p_Hash;
            m_Compressed = p_Compressed;
        }

        private bool InCatalog => m_Catalog.ContainsEntry(m_Hash) || m_Catalog.AuthoritativeCatalog?.ContainsEntry(m_Hash) == true;

        /// <summary>The sha1 the bundle names the payload by: the same payload, the same hash.</summary>
        internal Sha1 PayloadHash => m_Hash;

        /// <summary>The payload unpacked, of what is stored in compressed blocks.</summary>
        protected virtual RimeReader Unpack(RimeReader p_Stored) => new ZlibRimeReader(p_Stored);

        public virtual RimeReader GetReader()
        {
            var s_Reader = m_Catalog.ReadEntry(m_Hash);

            // If we're compressed, wrap in a Zlib reader.
            if (m_Compressed)
            {
                s_Reader = Unpack(s_Reader);

                // Wrap this inside a limited reader as well.
                s_Reader = new LimitedRimeReader(s_Reader, s_Reader.Length);;
            }

            return s_Reader;
        }

        public long GetCompressedSize()
        {
            return InCatalog ? m_Catalog[m_Hash].FileSize : 0;
        }

        public Sha1? GetCompressedHash()
        {
            return InCatalog ? m_Hash : null;
        }

        public long GetSize()
        {
            if (!m_Compressed)
                return m_Catalog[m_Hash].FileSize;

            using var s_Reader = GetReader();
            return s_Reader.Length;
        }

        public Sha1? GetSha1()
        {
            if (m_Compressed)
                return null;

            return m_Hash;
        }
    }
}
