using RimeLib.Content.Frostbite;
using RimeLib.Content.Frostbite2_0.Building;
using RimeLib.Content.Frostbite2_0.Frostbite.Bundles;
using RimeLib.Content.Frostbite2_0.Frostbite.Cas;
using RimeLib.Content.Frostbite2_0.Frostbite.Chunks;
using RimeLib.Content.Frostbite2_0.Frostbite.Sb;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.IO;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

internal sealed class ServerArchive(string p_Directory, ServerBundleScan p_Scan)
{
    private readonly CasCatalogWriter m_Catalog = new();
    private readonly Dictionary<(string Type, string Name, Sha1 Hash, long Size), int> m_Omitted = new();
    private int m_DbxCount;

    public void Write(TextWriter p_Writer)
    {
        foreach (var s_Source in p_Scan.Sources)
            WriteSuperbundle(s_Source, Path.Combine(p_Directory, s_Source.Name));

        var s_Data = Path.Combine(p_Directory, "Data");
        m_Catalog.Write(s_Data);
        WriteOmitted();

        var s_Catalog = new Catalog(Path.Combine(s_Data, "cas.cat"));
        VerifyCatalog(s_Catalog);
        foreach (var s_Source in p_Scan.Sources)
            VerifySuperbundle(Path.Combine(p_Directory, s_Source.Name), s_Catalog);

        p_Writer.WriteLine($"{p_Scan.Sources.Count} superbundles, {s_Catalog.Entries.Count} unique entries checked, {m_Omitted.Values.Sum() + m_DbxCount} omitted.");
        p_Writer.WriteLine($"{Directory.EnumerateFiles(p_Directory, "*", SearchOption.AllDirectories).Sum(p_File => new FileInfo(p_File).Length)} bytes on disk.");
    }

    private void WriteOmitted()
    {
        var s_Rows = m_Omitted
            .Select(p_Pair => (Text: $"{p_Pair.Key.Type}\t{p_Pair.Key.Name}\t{p_Pair.Key.Hash}\t{p_Pair.Key.Size}", Count: p_Pair.Value))
            .OrderBy(p_Row => p_Row.Text, StringComparer.Ordinal);

        using var s_Report = File.CreateText(Path.Combine(p_Directory, "omitted.tsv"));
        s_Report.Write("type\tname\thash\tbytes\tcount\n");
        s_Report.Write($"dbx\t*\t-\t-\t{m_DbxCount}\n");
        foreach (var (s_Text, s_Count) in s_Rows)
            s_Report.Write($"{s_Text}\t{s_Count}\n");
    }

    private void WriteSuperbundle(SuperbundleEntry p_Source, string p_Path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(p_Path)!);

        var s_Layout = p_Source.Toc.Layout;
        var s_Result = new SuperbundleLayout { Name = s_Layout.Name, Cas = true };
        using (var s_Output = new RimeWriter(File.Create(p_Path + ".sb")))
            s_Result.Bundles = SuperbundleSerializer.WriteCasBundles(Bundles(p_Source), s_Output).ToArray();

        var s_Chunks = new List<ChunkInfo>();
        using var s_Input = ServerBundleScan.OpenSuperbundle(p_Source);
        foreach (var s_Chunk in s_Layout.Chunks)
        {
            if (s_Chunk.Sha1 != null)
            {
                if (OmitChunk(s_Chunk.Id, s_Chunk.Sha1, s_Chunk.Size ?? 0))
                    continue;

                Copy(s_Chunk.Sha1, null);
                s_Chunks.Add(s_Chunk);
                continue;
            }

            s_Input.Seek(s_Chunk.Offset!.Value, SeekOrigin.Begin);
            var s_Data = s_Input.ReadBytes(checked((int)s_Chunk.Size!.Value));
            var s_Hash = Sha1.FromData(s_Data);
            if (!OmitChunk(s_Chunk.Id, s_Hash, s_Data.Length))
                s_Chunks.Add(new ChunkInfo { Id = s_Chunk.Id, Sha1 = m_Catalog.Add(s_Data) });
        }

        s_Result.Chunks = s_Chunks.ToArray();
        using var s_Writer = new RimeWriter(File.Create(p_Path + ".toc"));
        new TableOfContents<SuperbundleLayout>(s_Result).Serialize(s_Writer);
    }

    private IEnumerable<(string Id, DbObject Bundle)> Bundles(SuperbundleEntry p_Source)
    {
        var s_Layout = p_Source.Toc.Layout;
        using var s_Input = ServerBundleScan.OpenSuperbundle(p_Source);
        foreach (var s_Info in s_Layout.Bundles)
        {
            s_Input.Seek(s_Info.Offset, SeekOrigin.Begin);
            CasBundle s_Result;
            if (s_Layout.Cas == true)
            {
                (s_Result, _) = DbObjectConverter.FromDbObjectReader<CasBundle>(s_Input, s_Info.Size);
                PackCatalogBundle(s_Result);
            }
            else
            {
                s_Result = PackEmbeddedBundle(new BundleManifest(s_Input, p_Source, s_Info, false), s_Input);
            }

            yield return (s_Info.Id, DbObjectConverter.ToDbObject(s_Result));
        }
    }

    private CasBundle PackEmbeddedBundle(BundleManifest p_Bundle, RimeReader p_Reader)
    {
        Sha1 Store(long p_Offset, long p_Size)
        {
            p_Reader.Seek(p_Bundle.ContainedBundle.Offset + p_Offset, SeekOrigin.Begin);
            return m_Catalog.Add(p_Reader.ReadBytes(checked((int)p_Size)));
        }

        var s_Name = p_Bundle.ContainedBundle.Id;
        var s_Result = new CasBundle { Path = s_Name };
        s_Result.EbxEntries = p_Bundle.Ebx.Select(p_Ebx => new CasBundle.Ebx
        {
            Name = p_Ebx.Name,
            Hash = Store(p_Ebx.PayloadOffset, p_Ebx.PayloadSize),
            Size = p_Ebx.PayloadSize,
            OriginalSize = p_Ebx.GetSize()
        }).ToArray();

        var s_Resources = new List<CasBundle.Resource>();
        foreach (var s_Entry in p_Bundle.Resources)
        {
            if (OmitResource((ResourceType)s_Entry.ResourceType, s_Entry.Name, s_Entry.Hash, s_Entry.PayloadSize))
                continue;

            s_Resources.Add(new CasBundle.Resource
            {
                Name = s_Entry.Name,
                Hash = Store(s_Entry.PayloadOffset, s_Entry.PayloadSize),
                Size = s_Entry.PayloadSize,
                OriginalSize = s_Entry.GetSize(),
                ResourceType = (int)s_Entry.ResourceType,
                Meta = s_Entry.ResourceMeta
            });
        }

        s_Result.ResourceEntries = s_Resources.ToArray();
        var s_Chunks = new List<CasBundle.Chunk>();
        foreach (var s_Entry in p_Bundle.Chunks)
        {
            if (OmitChunk(s_Entry.Id, s_Entry.Hash, s_Entry.PayloadSize))
                continue;

            // Compressed ranges use the logical offset as the read origin. The stored slice starts at byte zero.
            if (s_Entry.RangeStart != 0 && !s_Entry.Compressed)
                throw new InvalidDataException($"Chunk {s_Entry.Id} in {s_Name} needs its original raw range.");

            s_Chunks.Add(new CasBundle.Chunk
            {
                Id = s_Entry.Id,
                Size = s_Entry.PayloadSize,
                Hash = Store(s_Entry.PayloadOffset, s_Entry.PayloadSize),
                RangeStart = 0,
                RangeEnd = checked((int)s_Entry.PayloadSize),
                LogicalOffset = checked((int)s_Entry.LogicalOffset)
            });
        }

        SetChunksAndTotalSize(s_Result, s_Chunks, s_Chunks.Select(_ => new ChunkEntry.ChunkMetaEntry()));
        return s_Result;
    }

    private static void SetChunksAndTotalSize(CasBundle p_Bundle, List<CasBundle.Chunk> p_Chunks, IEnumerable<ChunkEntry.ChunkMetaEntry> p_Meta)
    {
        // The game's bundles without chunks have neither list.
        p_Bundle.ChunkEntries = p_Chunks.Count == 0 ? null : p_Chunks.ToArray();
        p_Bundle.ChunkMeta = p_Chunks.Count == 0 ? null : p_Meta.ToArray();
        p_Bundle.TotalSize = p_Bundle.EbxEntries.Sum(p_Entry => p_Entry.Size) +
            p_Bundle.ResourceEntries.Sum(p_Entry => p_Entry.Size) + p_Chunks.Sum(p_Entry => p_Entry.Size);
    }

    private void Copy(Sha1 p_Hash, byte[]? p_Inline)
    {
        if (p_Inline != null || m_Catalog.Entries.ContainsKey(p_Hash))
            return;

        if (!m_Catalog.Add(p_Scan.ReadStored(p_Hash)).Equals(p_Hash))
            throw new InvalidDataException($"Stored input differs for {p_Hash}.");
    }

    private void PackCatalogBundle(CasBundle p_Bundle)
    {
        foreach (var s_Entry in p_Bundle.EbxEntries)
            Copy(s_Entry.Hash, s_Entry.InlineData);

        // Some retail bundles still list editor text that the game does not ship.
        m_DbxCount += p_Bundle.DbxEntries.Length;
        p_Bundle.DbxEntries = [];

        p_Bundle.ResourceEntries = Array.FindAll(p_Bundle.ResourceEntries,
            p_Entry => !OmitResource((ResourceType)p_Entry.ResourceType, p_Entry.Name, p_Entry.Hash, p_Entry.Size));
        foreach (var s_Resource in p_Bundle.ResourceEntries)
            Copy(s_Resource.Hash, s_Resource.InlineData);

        var s_Chunks = new List<CasBundle.Chunk>();
        var s_Meta = new List<ChunkEntry.ChunkMetaEntry>();
        var s_Source = p_Bundle.ChunkEntries ?? [];
        for (var i = 0; i < s_Source.Length; ++i)
        {
            var s_Chunk = s_Source[i];
            if (OmitChunk(s_Chunk.Id, s_Chunk.Hash, s_Chunk.Size))
                continue;

            Copy(s_Chunk.Hash, s_Chunk.InlineData);
            s_Chunks.Add(s_Chunk);
            s_Meta.Add(p_Bundle.ChunkMeta?[i] ?? new ChunkEntry.ChunkMetaEntry());
        }

        SetChunksAndTotalSize(p_Bundle, s_Chunks, s_Meta);
    }

    private bool OmitResource(ResourceType p_Type, string p_Name, Sha1 p_Hash, long p_Size) =>
        Omit(ServerBundleScan.IsUnusedByServer(p_Type) ? p_Type.ToString() : null, p_Name, p_Hash, p_Size);

    private bool OmitChunk(GUID p_Id, Sha1 p_Hash, long p_Size) =>
        Omit(p_Scan.OmittedType(p_Id), p_Id.ToString(), p_Hash, p_Size);

    private bool Omit(string? p_Type, string p_Name, Sha1 p_Hash, long p_Size)
    {
        if (p_Type == null || p_Scan.IsRequired(p_Hash))
            return false;

        var s_Entry = (p_Type, p_Name, p_Hash, p_Size);
        m_Omitted[s_Entry] = m_Omitted.GetValueOrDefault(s_Entry) + 1;
        return true;
    }

    private void VerifyCatalog(Catalog p_Catalog)
    {
        foreach (var s_Hash in m_Catalog.Entries.Keys)
        {
            if (p_Catalog.Entries[s_Hash].FileOffset == 0)
                throw new InvalidDataException($"Invalid offset for {s_Hash}. Zero is reserved for in-memory data.");

            using var s_Reader = p_Catalog.ReadEntry(s_Hash);
            if (!Sha1.FromData(s_Reader.ReadBytes(checked((int)s_Reader.Length))).Equals(s_Hash))
                throw new InvalidDataException($"Stored data differs for {s_Hash}.");
        }
    }

    private static void VerifySuperbundle(string p_Path, Catalog p_Catalog)
    {
        var s_Layout = AssetPartitions.ReadToc(p_Path).Layout;
        using var s_Reader = new RimeReader(File.OpenRead(p_Path + ".sb"));
        foreach (var s_Info in s_Layout.Bundles)
        {
            s_Reader.Seek(s_Info.Offset, SeekOrigin.Begin);
            var s_Bytes = s_Reader.ReadBytes(checked((int)s_Info.Size));
            if (!Sha1.FromData(s_Bytes).Equals(s_Info.Checksum))
                throw new InvalidDataException($"Invalid manifest of {s_Info.Id}.");

            using var s_Data = new RimeReader(new MemoryStream(s_Bytes));
            var (s_Bundle, _) = DbObjectConverter.FromDbObjectReader<CasBundle>(s_Data, s_Info.Size);
            foreach (var s_Entry in s_Bundle.EbxEntries)
                Check(s_Entry.Hash, s_Entry.InlineData);
            foreach (var s_Entry in s_Bundle.ResourceEntries)
                Check(s_Entry.Hash, s_Entry.InlineData);
            foreach (var s_Entry in s_Bundle.ChunkEntries ?? [])
                Check(s_Entry.Hash, s_Entry.InlineData);
        }

        foreach (var s_Chunk in s_Layout.Chunks)
            Check(s_Chunk.Sha1!, null);

        void Check(Sha1 p_Hash, byte[]? p_Inline)
        {
            if (p_Inline == null ? !p_Catalog.ContainsEntry(p_Hash) : !Sha1.FromData(p_Inline).Equals(p_Hash))
                throw new InvalidDataException($"Missing or invalid data for {p_Hash}.");
        }
    }
}
