using System.Collections.Generic;
using System.IO;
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

        /// <summary>The size of what is before each payload in a .cas file.</summary>
        public const int c_HeaderSize = 32;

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

            var s_Stream = FindStreamWithSpace(c_HeaderSize + p_Data.Length, out var s_Index);

            m_Entries[s_Hash] = new CatalogEntry(m_Catalog)
            {
                Hash = s_Hash,
                FileNumber = m_StartIndex + s_Index,
                FileOffset = WritePayload(s_Stream, s_Hash, p_Data),
                FileSize = (uint)p_Data.Length,
            };

            return s_Hash;
        }

        /// <summary>
        /// Writes a payload behind a header, as in the game's own files. None is so at the start of a file, which the game needs:
        /// it takes a range that begins at 0 for one in memory.
        /// </summary>
        /// <returns>Where the payload is, for the catalogue.</returns>
        public static uint WritePayload(Stream p_File, Sha1 p_Hash, byte[] p_Data)
        {
            var s_Writer = new RimeWriter(p_File, Endianness.LittleEndian, false);
            s_Writer.Write([0xFA, 0xCE, 0x0F, 0xF0]);
            p_Hash.Serialize(s_Writer);
            s_Writer.Write(p_Data.Length);
            s_Writer.Write(0);
            s_Writer.Flush();
            var s_Offset = (uint)p_File.Position;
            p_File.Write(p_Data);
            return s_Offset;
        }

        /// <summary>
        /// Writes the obfuscated catalog and its files, cas_NN.cas for cas.cat, into <paramref name="p_Directory"/>.
        /// </summary>
        public void Write(string p_Directory, string p_CatalogName = "cas.cat")
        {
            Directory.CreateDirectory(p_Directory);

            // Write the data files.
            for (var s_I = 0; s_I < m_CasStreams.Count; ++s_I)
            {
                var s_Path = Path.Combine(p_Directory, Catalog.CasName(p_CatalogName, m_StartIndex + (uint)s_I));
                SharedFileStream.Release(s_Path);
                using var s_File = new FileStream(s_Path, FileMode.Create, FileAccess.Write);
                m_CasStreams[s_I].WriteTo(s_File);
            }

            WriteCatalog(Path.Combine(p_Directory, p_CatalogName), m_Entries.Values);
        }

        public static void WriteCatalog(string p_Path, IEnumerable<CatalogEntry> p_Entries)
        {
            // The catalogue body is the magic twice, then the entries.
            byte[] s_Body;
            using (var s_BodyStream = new MemoryStream())
            {
                using var s_BodyWriter = new RimeWriter(s_BodyStream, Endianness.LittleEndian, false);
                s_BodyWriter.Write(Catalog.c_Nyan);
                s_BodyWriter.Write(Catalog.c_Nyan);

                foreach (var s_Entry in p_Entries)
                    s_Entry.Serialize(s_BodyWriter);

                s_BodyWriter.Flush();
                s_Body = s_BodyStream.ToArray();
            }

            // The obfuscation header has the XOR disabled, so the body is stored as it is.
            var s_Stored = new MemoryStream();
            using (var s_CatWriter = new RimeWriter(s_Stored, Endianness.LittleEndian, false))
                FileObfuscation.Serialize(s_CatWriter, s_Body);

            SharedFileStream.Release(p_Path);
            using var s_CatFile = new FileStream(p_Path, FileMode.Create, FileAccess.Write);
            s_CatFile.Write(s_Stored.ToArray());
            s_CatFile.Flush(true);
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
