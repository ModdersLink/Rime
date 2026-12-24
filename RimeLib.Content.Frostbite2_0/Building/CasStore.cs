using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite2_0.Frostbite.Cas;
using RimeLib.Frostbite.Core;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2_0.Building
{
    /// <summary>
    /// A cas.cat with its cas_NN.cas files that builds add to, so that what several levels need is there once. Nothing that
    /// is in it moves or goes away: a game that has read the catalog can go on reading the files while a build adds to them.
    /// </summary>
    public sealed class CasStore : IPayloadStore
    {
        // An offset has 32 bits, and a file number 8. A stock Venice Unleashed client can download files of this size.
        private const long c_MaxFileSize = 200L << 20;
        private const uint c_MaxFiles = byte.MaxValue;

        private readonly string m_Folder;
        private readonly Catalog m_Catalog;
        private readonly long m_Limit;
        private uint m_File;
        private long m_End;
        private bool m_Changed;

        public CasStore(string p_Folder, long p_Limit = c_MaxFileSize)
        {
            m_Folder = p_Folder;
            m_Limit = p_Limit;
            m_Catalog = File.Exists(CatalogPath) ? new Catalog(CatalogPath) : new Catalog();
            m_File = m_Catalog.Entries.Values.Select(p_E => p_E.FileNumber).DefaultIfEmpty(1u).Max();
            m_End = m_Catalog.Entries.Values.Where(p_E => p_E.FileNumber == m_File).Select(p_E => (long)p_E.FileOffset + p_E.FileSize).DefaultIfEmpty(0).Max();
        }

        private string CatalogPath => Path.Join(m_Folder, "cas.cat");

        public IReadOnlyCollection<Sha1> Hashes => (IReadOnlyCollection<Sha1>)m_Catalog.Entries.Keys;

        public void Add(Sha1 p_Hash, byte[] p_Data)
        {
            if (m_Catalog.ContainsEntry(p_Hash))
                return;

            if (m_End > 0 && m_End + p_Data.Length > m_Limit)
            {
                if (m_File == c_MaxFiles)
                    throw new InvalidOperationException($"The catalog in {m_Folder} has no room left.");
                ++m_File;
                m_End = 0;
            }

            Directory.CreateDirectory(m_Folder);
            var s_Path = Path.Join(m_Folder, $"cas_{m_File:D2}.cas");
            SharedFileStream.Release(s_Path);
            // What a build that stopped halfway left behind the last entry is written over.
            using (var s_File = new FileStream(s_Path, FileMode.OpenOrCreate, FileAccess.Write, FileShare.Read))
            {
                s_File.Seek(m_End, SeekOrigin.Begin);
                s_File.Write(p_Data);
            }

            m_Catalog.Entries[p_Hash] = new CatalogEntry(m_Catalog) { Hash = p_Hash, FileNumber = m_File, FileOffset = (uint)m_End, FileSize = (uint)p_Data.Length };
            m_End += p_Data.Length;
            m_Changed = true;
        }

        public void Save()
        {
            if (!m_Changed)
                return;

            CasCatalogWriter.WriteCatalog(CatalogPath + ".new", m_Catalog.Entries.Values.OrderBy(p_E => p_E.FileNumber).ThenBy(p_E => p_E.FileOffset));
            File.Move(CatalogPath + ".new", CatalogPath, true);
            m_Changed = false;
        }
    }
}
