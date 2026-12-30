using RimeLib.Content.Frostbite;
using RimeLib.Content.Frostbite2_0.Frostbite.Bundles;
using RimeLib.Content.Frostbite2_0.Frostbite.Cas;
using RimeLib.Content.Frostbite2_0.Frostbite.Sb;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.IO;
using RimeLib.IO.Conversion;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

internal sealed class ServerBundleScan(string p_Game)
{
    private readonly HashSet<Sha1> m_Required = new();
    private readonly ChunkOwners m_Owners = new();
    private readonly Catalog m_Catalog = new(Path.Combine(p_Game, "Data", "cas.cat"));
    private readonly HashSet<Sha1> m_Read = new();
    private readonly List<(GUID Id, Sha1 Hash)> m_Chunks = new();

    public List<SuperbundleEntry> Sources { get; } = new();

    public void Read()
    {
        var s_Files = Directory.EnumerateFiles(Path.Combine(p_Game, "Data"), "*.toc", SearchOption.AllDirectories)
            .Where(p_Path => !Path.GetFileName(p_Path).Equals("layout.toc", StringComparison.OrdinalIgnoreCase))
            .Select(p_Path => Path.GetRelativePath(p_Game, p_Path).Replace('\\', '/'))
            .Order(StringComparer.Ordinal);

        foreach (var s_File in s_Files)
        {
            var s_Name = Path.ChangeExtension(s_File, null);
            var s_Path = Path.Combine(p_Game, s_Name);
            var s_Source = new SuperbundleEntry(s_Name, s_Path, AssetPartitions.ReadToc(s_Path));
            Sources.Add(s_Source);
            ReadSuperbundle(s_Source);
        }

        if (Sources.Count == 0)
            throw new InvalidDataException("No superbundles in the selected game.");

        foreach (var (s_Id, s_Hash) in m_Chunks)
        {
            if (m_Owners.OmittedType(s_Id) == null)
                m_Required.Add(s_Hash);
        }
    }

    public static RimeReader OpenSuperbundle(SuperbundleEntry p_Source) =>
        new(File.OpenRead(p_Source.Path + ".sb"), p_Source.Toc.Layout.Cas == true ? Endianness.LittleEndian : Endianness.BigEndian);

    public bool IsRequired(Sha1 p_Hash) => m_Required.Contains(p_Hash);

    public string? OmittedType(GUID p_Id) => m_Owners.OmittedType(p_Id);

    public byte[] ReadStored(Sha1 p_Hash)
    {
        using var s_Reader = m_Catalog.ReadEntry(p_Hash);
        return s_Reader.ReadBytes(checked((int)s_Reader.Length));
    }

    private void ReadSuperbundle(SuperbundleEntry p_Source)
    {
        var s_Layout = p_Source.Toc.Layout;
        foreach (var s_Chunk in s_Layout.Chunks)
        {
            if (s_Chunk.Sha1 != null)
            {
                CheckEntry(p_Source.Name, s_Chunk.Id.ToString(), s_Chunk.Sha1, null);
                m_Chunks.Add((s_Chunk.Id, s_Chunk.Sha1));
            }
        }

        if (s_Layout.Bundles.Length == 0)
            return;

        using var s_Reader = OpenSuperbundle(p_Source);
        foreach (var s_Info in s_Layout.Bundles)
        {
            if (s_Info.Base == true || s_Info.Delta == true)
                throw new InvalidDataException($"Unsupported layered bundle {s_Info.Id}. Use the current game with all content under Data.");

            s_Reader.Seek(s_Info.Offset, SeekOrigin.Begin);
            if (s_Layout.Cas == true)
            {
                var (s_Bundle, _) = DbObjectConverter.FromDbObjectReader<CasBundle>(s_Reader, s_Info.Size);
                ReadCatalogBundle(s_Bundle);
            }
            else
            {
                ReadEmbeddedBundle(new BundleManifest(s_Reader, p_Source, s_Info, false));
            }
        }
    }

    private void ReadEmbeddedBundle(BundleManifest p_Bundle)
    {
        foreach (var s_Entry in p_Bundle.Ebx)
            ReadPartition(s_Entry.Name, s_Entry.Hash, s_Entry.ReadAll);

        foreach (var s_Resource in p_Bundle.Resources)
            ReadResource(s_Resource.Name, (ResourceType)s_Resource.ResourceType, s_Resource.Hash, s_Resource.ReadAll);

        foreach (var s_Chunk in p_Bundle.Chunks)
            m_Chunks.Add((s_Chunk.Id, s_Chunk.Hash));
    }

    private void ReadCatalogBundle(CasBundle p_Bundle)
    {
        foreach (var s_Entry in p_Bundle.EbxEntries)
        {
            CheckEntry(p_Bundle.Path, s_Entry.Name, s_Entry.Hash, s_Entry.InlineData);
            ReadPartition(s_Entry.Name, s_Entry.Hash, () => ReadEntry(s_Entry.Hash, s_Entry.InlineData, s_Entry.OriginalSize));
        }

        foreach (var s_Resource in p_Bundle.ResourceEntries)
        {
            CheckEntry(p_Bundle.Path, s_Resource.Name, s_Resource.Hash, s_Resource.InlineData);
            ReadResource(s_Resource.Name, (ResourceType)s_Resource.ResourceType, s_Resource.Hash,
                () => ReadEntry(s_Resource.Hash, s_Resource.InlineData, s_Resource.OriginalSize));
        }

        var s_Chunks = p_Bundle.ChunkEntries ?? [];
        for (var i = 0; i < s_Chunks.Length; ++i)
        {
            var s_Chunk = s_Chunks[i];
            CheckEntry(p_Bundle.Path, s_Chunk.Id.ToString(), s_Chunk.Hash, s_Chunk.InlineData);
            if (i < p_Bundle.ChunkMeta?.Length)
                m_Owners.AddMeta(s_Chunk.Id, (uint)p_Bundle.ChunkMeta[i].AssetNameHash);

            m_Chunks.Add((s_Chunk.Id, s_Chunk.Hash));
        }
    }

    private void ReadPartition(string p_Name, Sha1 p_Hash, Func<byte[]> p_Read)
    {
        m_Required.Add(p_Hash);
        if (m_Read.Add(p_Hash))
            m_Owners.ReadPartition(p_Name, p_Read());
    }

    private void ReadResource(string p_Name, ResourceType p_Type, Sha1 p_Hash, Func<byte[]> p_Read)
    {
        if (!IsUnusedByServer(p_Type))
            m_Required.Add(p_Hash);

        m_Owners.AddResourceName(p_Name, p_Type);
        if (ChunkOwners.HasChunks(p_Type) && m_Read.Add(p_Hash))
            m_Owners.ReadResource(p_Type, p_Read());
    }

    private void CheckEntry(string p_Bundle, string p_Name, Sha1 p_Hash, byte[]? p_Inline)
    {
        if (p_Inline == null && !m_Catalog.ContainsEntry(p_Hash))
            throw new InvalidDataException($"Missing catalog entry {p_Hash} for {p_Name} in {p_Bundle}.");
    }

    private byte[] ReadEntry(Sha1 p_Hash, byte[]? p_Inline, long? p_OriginalSize)
    {
        var s_Data = p_Inline ?? ReadStored(p_Hash);
        if (p_OriginalSize == null || p_OriginalSize == s_Data.Length)
            return s_Data;

        using var s_Reader = new ZlibRimeReader(new RimeReader(new MemoryStream(s_Data)));
        return s_Reader.ReadBytes(checked((int)s_Reader.Length));
    }

    public static bool IsUnusedByServer(ResourceType p_Type) => p_Type is
        ResourceType.DxTexture or ResourceType.ITexture or
        ResourceType.RenderTexture or ResourceType.MovieTexture or
        ResourceType.MeshSet or ResourceType.SwfMovie or
        ResourceType.OccluderMesh or ResourceType.IShaderDatabase or
        ResourceType.EnlightenDatabase or ResourceType.EnlightenShaderDatabase or
        ResourceType.EnlightenSystem or ResourceType.EnlightenProbeSet or
        ResourceType.StaticEnlightenDatabase or ResourceType.VisualTerrain or
        ResourceType.TerrainDecals or ResourceType.ImpulseResponse;
}
