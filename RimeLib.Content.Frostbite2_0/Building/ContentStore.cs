using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Win32.SafeHandles;
using RimeLib.Content.Building;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2_0.Building
{
    /// <summary>
    /// The store of <see cref="IContentStore"/>. Each run adds new cas files and never changes one. The index beside a cas file
    /// (cas_NN.index) lists its data and the conversions of that run. Only a cas file with an index is part of the store, so a
    /// run that is stopped has no effect. The catalog (cas.cat) is made from the indexes.
    /// </summary>
    public sealed partial class ContentStore : IContentStore
    {
        private const uint c_IndexMagic = 0x58444E49;

        private const string c_New = ".new";

        private readonly Lock m_Lock = new();
        private readonly Dictionary<Sha1, Place> m_Data = new();
        private readonly Dictionary<Sha1, StoredData> m_Conversions = new();
        private readonly Dictionary<uint, SafeFileHandle> m_Files = new();

        // What this run added.
        private readonly List<uint> m_NewFiles = new();
        private readonly List<(Sha1 Inputs, StoredData Result)> m_NewConversions = new();
        private uint m_NextFile = 1;
        private long m_End;

        private string m_Folder = "";
        private FileStream? m_FolderLock;

        private readonly record struct Place(uint File, uint Offset, uint Size);

        [GeneratedRegex(@"^cas_(\d{2,})\.cas$")]
        private static partial Regex CasName();

        [GeneratedRegex(@"^cas_(\d{2,})\.index$")]
        private static partial Regex IndexName();

        public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

        public void Open(string p_Folder)
        {
            m_Folder = Directory.CreateDirectory(p_Folder).FullName;
            m_FolderLock = new FileStream(Path.Combine(m_Folder, "store.lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);

            var s_Indexes = Numbers(IndexName());
            foreach (var s_File in s_Indexes)
                ReadIndex(s_File);

            foreach (var s_File in Numbers(CasName()).Except(s_Indexes))
                File.Delete(CasPath(s_File));

            m_NextFile = s_Indexes.LastOrDefault() + 1;
            WriteCatalog();

            // Temporary files can take gigabytes, and the temporary folder of the system is often small or in memory.
            SpooledBytes.Folder = Directory.CreateDirectory(Path.Combine(m_Folder, "temp")).FullName;
            foreach (var s_File in Directory.EnumerateFiles(SpooledBytes.Folder, "*" + SpooledBytes.c_Extension))
                File.Delete(s_File);
        }

        public StoredData Add(Stream p_Data, bool p_Compress)
        {
            var s_OriginalSize = p_Data.Length - p_Data.Position;
            byte[] s_Stored;
            if (p_Compress)
            {
                s_Stored = SegmentCompressor.CompressAll(p_Data);
            }
            else
            {
                s_Stored = new byte[s_OriginalSize];
                p_Data.ReadExactly(s_Stored);
            }

            var s_Hash = Sha1.FromData(s_Stored);
            lock (m_Lock)
            {
                if (!m_Data.ContainsKey(s_Hash))
                    m_Data[s_Hash] = Write(s_Hash, s_Stored);
            }

            return new StoredData(s_Hash, s_Stored.Length, s_OriginalSize);
        }

        public StoredData Convert(Sha1 p_Inputs, Func<StoredData> p_Convert)
        {
            lock (m_Lock)
            {
                if (m_Conversions.TryGetValue(p_Inputs, out var s_Known) && m_Data.ContainsKey(s_Known.Hash))
                    return s_Known;
            }

            var s_Result = p_Convert();
            lock (m_Lock)
            {
                if (!m_Conversions.TryGetValue(p_Inputs, out var s_Known) || s_Known != s_Result)
                {
                    m_Conversions[p_Inputs] = s_Result;
                    m_NewConversions.Add((p_Inputs, s_Result));
                }
            }

            return s_Result;
        }

        public byte[] Read(Sha1 p_Hash)
        {
            SafeFileHandle? s_File;
            Place s_Place;
            lock (m_Lock)
            {
                s_Place = m_Data[p_Hash];
                if (!m_Files.TryGetValue(s_Place.File, out s_File))
                    m_Files[s_Place.File] = s_File = File.OpenHandle(CasPath(s_Place.File));
            }

            var s_Data = new byte[s_Place.Size];
            for (var s_Read = 0; s_Read < s_Data.Length;)
            {
                var s_Count = RandomAccess.Read(s_File, s_Data.AsSpan(s_Read), s_Place.Offset + s_Read);
                if (s_Count == 0)
                    throw new EndOfStreamException($"'{CasPath(s_Place.File)}' ends too early.");
                s_Read += s_Count;
            }

            return s_Data;
        }

        public void Commit()
        {
            lock (m_Lock)
            {
                // A run that only found data that is there already has conversions to keep, but no cas file.
                if (m_NewFiles.Count == 0 && m_NewConversions.Count > 0)
                    m_NewFiles.Add(m_NextFile++);

                foreach (var s_File in m_NewFiles)
                {
                    if (m_Files.TryGetValue(s_File, out var s_Handle))
                        RandomAccess.FlushToDisk(s_Handle);

                    // The conversions can name the data of all the files, so they are in the last index.
                    WriteIndex(s_File, s_File == m_NewFiles[^1] ? m_NewConversions : []);
                }

                m_NewFiles.Clear();
                m_NewConversions.Clear();
                WriteCatalog();
            }
        }

        public void Dispose()
        {
            foreach (var s_File in m_Files.Values)
                s_File.Dispose();
            m_Files.Clear();
            m_FolderLock?.Dispose();
        }

        private string CasPath(uint p_File) => Path.Combine(m_Folder, $"cas_{p_File:D2}.cas");

        private string IndexPath(uint p_File) => Path.Combine(m_Folder, $"cas_{p_File:D2}.index");

        private List<uint> Numbers(Regex p_Name) => Directory.EnumerateFiles(m_Folder)
            .Select(p_File => p_Name.Match(Path.GetFileName(p_File)))
            .Where(p_Match => p_Match.Success)
            .Select(p_Match => uint.Parse(p_Match.Groups[1].Value))
            .Order()
            .ToList();

        private Place Write(Sha1 p_Hash, byte[] p_Data)
        {
            // The catalog has 4 bytes for an offset.
            if (m_NewFiles.Count == 0 || m_End + CasCatalogWriter.c_EntryHeaderSize > uint.MaxValue)
            {
                m_NewFiles.Add(m_NextFile);
                m_Files[m_NextFile] = File.OpenHandle(CasPath(m_NextFile), FileMode.CreateNew, FileAccess.ReadWrite, FileShare.Read);
                ++m_NextFile;
                m_End = 0;
            }

            var s_Number = m_NewFiles[^1];
            using var s_Header = new MemoryStream();
            CasCatalogWriter.WriteEntryHeader(s_Header, p_Hash, p_Data.Length);
            RandomAccess.Write(m_Files[s_Number], [s_Header.ToArray(), p_Data], m_End);

            var s_Offset = m_End + s_Header.Length;
            m_End = s_Offset + p_Data.Length;
            return new Place(s_Number, (uint)s_Offset, (uint)p_Data.Length);
        }

        private void WriteIndex(uint p_File, IReadOnlyCollection<(Sha1 Inputs, StoredData Result)> p_Conversions)
        {
            using var s_Index = new MemoryStream();
            using var s_Writer = new BinaryWriter(s_Index);
            s_Writer.Write(c_IndexMagic);

            var s_Data = m_Data.Where(p_Data => p_Data.Value.File == p_File).ToList();
            s_Writer.Write(s_Data.Count);
            foreach (var (s_Hash, s_Place) in s_Data)
            {
                s_Writer.Write(s_Hash.Hash);
                s_Writer.Write(s_Place.Offset);
                s_Writer.Write(s_Place.Size);
            }

            s_Writer.Write(p_Conversions.Count);
            foreach (var (s_Inputs, s_Result) in p_Conversions)
            {
                s_Writer.Write(s_Inputs.Hash);
                s_Writer.Write(s_Result.Hash.Hash);
                s_Writer.Write(s_Result.Size);
                s_Writer.Write(s_Result.OriginalSize);
            }

            s_Writer.Flush();
            Replace(IndexPath(p_File), s_Index.ToArray());
        }

        private void ReadIndex(uint p_File)
        {
            using var s_Reader = new BinaryReader(File.OpenRead(IndexPath(p_File)));
            if (s_Reader.ReadUInt32() != c_IndexMagic)
                throw new InvalidDataException($"'{IndexPath(p_File)}' is not an index of a store.");

            var s_Cas = new FileInfo(CasPath(p_File));
            var s_Length = s_Cas.Exists ? s_Cas.Length : 0;
            for (var s_Left = s_Reader.ReadInt32(); s_Left > 0; --s_Left)
            {
                var s_Hash = new Sha1(s_Reader.ReadBytes(20));
                var s_Place = new Place(p_File, s_Reader.ReadUInt32(), s_Reader.ReadUInt32());

                // What a deleted or cut cas file does not have anymore is stored again.
                if ((long)s_Place.Offset + s_Place.Size <= s_Length)
                    m_Data[s_Hash] = s_Place;
            }

            for (var s_Left = s_Reader.ReadInt32(); s_Left > 0; --s_Left)
            {
                var s_Inputs = new Sha1(s_Reader.ReadBytes(20));
                m_Conversions[s_Inputs] = new StoredData(new Sha1(s_Reader.ReadBytes(20)), s_Reader.ReadInt64(), s_Reader.ReadInt64());
            }
        }

        private void WriteCatalog()
        {
            using var s_Catalog = new MemoryStream();
            CasCatalogWriter.WriteCatalog(s_Catalog, m_Data.Select(p_Data => (p_Data.Key, p_Data.Value.File, p_Data.Value.Offset, p_Data.Value.Size)));

            var s_Path = Path.Combine(m_Folder, "cas.cat");
            var s_Bytes = s_Catalog.ToArray();
            if (!File.Exists(s_Path) || !File.ReadAllBytes(s_Path).AsSpan().SequenceEqual(s_Bytes))
                Replace(s_Path, s_Bytes);
        }

        /// <summary>Writes a file so that it always has its old or its new content.</summary>
        private static void Replace(string p_Path, byte[] p_Data)
        {
            using (var s_File = new FileStream(p_Path + c_New, FileMode.Create, FileAccess.Write))
            {
                s_File.Write(p_Data);
                s_File.Flush(true);
            }

            File.Move(p_Path + c_New, p_Path, true);
        }
    }
}
