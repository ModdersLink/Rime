using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Content.Frostbite2_0.Frostbite.Cas;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Fs;
using RimeLib.IO;
using RimeLib.IO.Conversion;

namespace RimeLib.Content.Frostbite2_0.Building
{
    /// <summary>
    /// Writes a catalogue (cas.cat) and its data files (cas_NN.cas), the write side of
    /// <see cref="Catalog"/>. Blobs are content-addressed by the sha1 of their stored bytes and
    /// de-duplicated, so a bundle can reference new data by sha1.
    ///
    /// Whether a blob is stored compressed as a zlib block or raw is up to the caller; this stores
    /// the exact bytes it is given and hashes them. The catalogue itself is written with the
    /// obfuscation header the game's loader expects, with the XOR disabled.
    /// </summary>
    public class CasCatalogWriter
    {
        // Frostbite caps a single cas file at 1 GiB.
        private const long c_MaxCasSize = 1073741824;
        internal const int c_EntryHeaderSize = 32;

        private readonly uint m_StartIndex;
        private readonly List<MemoryStream> m_CasStreams = new();
        private readonly Dictionary<Sha1, CatalogEntry> m_Entries = new();
        private readonly Catalog m_Catalog = new();

        /// <param name="p_StartIndex">First cas file number. The game numbers its own from 1, so a mod
        /// should start past the base files.</param>
        public CasCatalogWriter(uint p_StartIndex = 1)
        {
            m_StartIndex = p_StartIndex;
        }

        public IReadOnlyDictionary<Sha1, CatalogEntry> Entries => m_Entries;

        /// <summary>
        /// Stores the exact bytes given and returns their sha1. Adding the same bytes twice returns the
        /// existing hash without storing them again.
        /// </summary>
        public Sha1 Add(byte[] p_Data)
        {
            var s_Hash = Sha1.FromData(p_Data);

            if (m_Entries.ContainsKey(s_Hash))
                return s_Hash;

            var s_Stream = FindStreamWithSpace(c_EntryHeaderSize + p_Data.LongLength, out var s_Index);

            WriteEntryHeader(s_Stream, s_Hash, p_Data.Length);

            m_Entries[s_Hash] = new CatalogEntry(m_Catalog)
            {
                Hash = s_Hash,
                FileNumber = m_StartIndex + s_Index,
                FileOffset = (uint)s_Stream.Position,
                FileSize = (uint)p_Data.Length,
            };

            s_Stream.Write(p_Data, 0, p_Data.Length);

            return s_Hash;
        }

        /// <summary>
        /// Writes cas_NN.cas files and the obfuscated cas.cat into <paramref name="p_Directory"/>.
        /// </summary>
        public void Write(string p_Directory, string p_CatalogName = "cas.cat")
        {
            Directory.CreateDirectory(p_Directory);

            // Write the data files.
            for (var s_I = 0; s_I < m_CasStreams.Count; ++s_I)
            {
                var s_Path = Path.Combine(p_Directory, $"cas_{m_StartIndex + s_I:D2}.cas");
                SharedFileStream.Release(s_Path);
                using var s_File = new FileStream(s_Path, FileMode.Create, FileAccess.Write);
                m_CasStreams[s_I].WriteTo(s_File);
            }

            var s_CatalogPath = Path.Combine(p_Directory, p_CatalogName);
            SharedFileStream.Release(s_CatalogPath);
            using var s_CatFile = new FileStream(s_CatalogPath, FileMode.Create, FileAccess.Write);
            WriteCatalog(s_CatFile, m_Entries.Values.Select(p_Entry => (p_Entry.Hash, p_Entry.FileNumber, p_Entry.FileOffset, p_Entry.FileSize)));
        }

        /// <summary>
        /// Writes what is before the data of an entry in a cas file. The game takes an entry at offset zero for data in memory.
        /// With this header, which its own files have too, no entry starts there.
        /// </summary>
        internal static void WriteEntryHeader(Stream p_Stream, Sha1 p_Hash, int p_Size)
        {
            using var s_Header = new RimeWriter(p_Stream, Endianness.LittleEndian, false);
            s_Header.Write(0xF00FCEFAu);
            p_Hash.Serialize(s_Header);
            s_Header.Write((uint)p_Size);
            s_Header.Write(0u);
        }

        internal static void WriteCatalog(Stream p_Stream, IEnumerable<(Sha1 Hash, uint File, uint Offset, uint Size)> p_Entries)
        {
            // The catalogue body is the magic twice, then the entries.
            using var s_Body = new MemoryStream();
            using var s_BodyWriter = new RimeWriter(s_Body, Endianness.LittleEndian, false);
            s_BodyWriter.Write(Catalog.c_Nyan);
            s_BodyWriter.Write(Catalog.c_Nyan);

            var s_Catalog = new Catalog();
            foreach (var (s_Hash, s_File, s_Offset, s_Size) in p_Entries)
                new CatalogEntry(s_Catalog) { Hash = s_Hash, FileNumber = s_File, FileOffset = s_Offset, FileSize = s_Size }.Serialize(s_BodyWriter);

            s_BodyWriter.Flush();

            // The obfuscation header has the XOR disabled, so the body is stored as it is.
            using var s_Writer = new RimeWriter(p_Stream, Endianness.LittleEndian, false);
            FileObfuscation.Serialize(s_Writer, s_Body.ToArray());
        }

        private MemoryStream FindStreamWithSpace(long p_Length, out uint p_Index)
        {
            for (var s_I = 0u; s_I < m_CasStreams.Count; ++s_I)
            {
                if (m_CasStreams[(int)s_I].Length + p_Length <= c_MaxCasSize)
                {
                    p_Index = s_I;
                    return m_CasStreams[(int)s_I];
                }
            }

            var s_New = new MemoryStream();
            m_CasStreams.Add(s_New);
            p_Index = (uint)(m_CasStreams.Count - 1);
            return s_New;
        }
    }
}
