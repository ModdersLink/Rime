using RimeLib.Content.Building;
using RimeLib.Content.Frostbite2016_4.Frostbite.Bundles;
using RimeLib.Content.Frostbite2016_4.Frostbite.Cas;
using RimeLib.Content.Frostbite2016_4.Frostbite.Sb;
using RimeLib.Content.Frostbite2016_4.Mounting;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.Frostbite.Fs;
using RimeLib.IO;
using RimeLib.IO.Conversion;

namespace RimeLib.Content.Frostbite2016_4.Building;

/// <summary>
/// Writes superbundles for games whose bundles are in cas files and listed by tocs. What was mounted from the game stays where
/// it is stored; everything else goes to new cas files.
/// </summary>
public sealed class SuperbundleSerializer : ISuperbundleSerializer
{
    private const string c_Layout = "layout.toc";
    private const int c_SbAlignment = 4;
    private const int c_MetaSize = 16;
    private const uint c_BlockMask = 0xFFFF;

    private List<string> m_Warnings = [];
    private CasStorage m_Storage = null!;
    private GameFormat m_Format = null!;
    private CasWriter m_Writer = null!;
    private int m_References;
    private int m_New;

    public IReadOnlyList<string> Warnings => m_Warnings;

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2018_2, EngineType.Frostbite2021_1, EngineType.Frostbite2024_1, EngineType.Frostbite2025_1];

    public void Serialize(SuperbundleDescriptor p_Descriptor, Stream p_OutputSbStream, Stream p_OutputTocStream)
    {
        var s_Output = p_Descriptor.CasOutput ?? throw new InvalidOperationException("This game keeps all data in cas files. Say where to write new ones.");
        if (Path.GetFullPath(s_Output.OutputPath).TrimEnd(Path.DirectorySeparatorChar) == Path.GetFullPath(s_Output.GamePath).TrimEnd(Path.DirectorySeparatorChar))
            throw new ArgumentException("The output can't be the game's own folder.", nameof(p_Descriptor));

        if (p_Descriptor.CasTocChunks.Count > 0)
            throw new NotSupportedException("This game has no catalogs to refer to chunks by their hash.");

        var s_Content = CasEngineMounter.ReadContentManifest(s_Output.GamePath);
        if (s_Content.Manifest != null)
            throw new NotSupportedException("This game lists all bundles in one manifest, which can't be written yet.");

        m_Warnings = [];
        m_References = m_New = 0;
        m_Storage = new CasStorage(s_Output.GamePath, s_Content.Install.Chunks);
        m_Format = GameFormat.Detect(s_Output.GamePath, m_Storage);

        var s_Root = s_Output.Root;
        var s_LayoutPath = Path.Join(s_Output.OutputPath, s_Root, c_Layout);
        var s_Layout = new LayoutUpdate(File.Exists(s_LayoutPath) ? s_LayoutPath : Path.Join(s_Output.GamePath, s_Root, c_Layout));

        var s_Package = m_Storage.GetPackage(s_Output.Package) with { Layer = (ushort)(s_Root == "Patch" ? 1 : 0) };
        var s_Folder = Path.Join(s_Output.OutputPath, s_Root, s_Output.Package);
        Toc s_Toc;

        using (m_Writer = new CasWriter(s_Folder, s_Package with { Number = FindFreeNumber(s_Output, s_Root, s_Layout, s_Package) }))
        {
            var s_Position = 0L;
            var s_Bundles = p_Descriptor.Bundles.Select(p_Bundle =>
            {
                s_Position = (s_Position + c_SbAlignment - 1) / c_SbAlignment * c_SbAlignment;
                var s_Plan = Write(p_Bundle.Value, s_Position);
                s_Position += s_Plan.GetSize();
                return new TocBundle(p_Descriptor.TocIds.GetValueOrDefault(p_Bundle.Key) ?? p_Bundle.Value.BundleName, s_Plan);
            }).ToArray();

            s_Toc = new Toc
            {
                Flags = m_Format.HasSb ? TocFlags.None : TocFlags.HasCompressedNames,
                Bundles = s_Bundles,
                Chunks = p_Descriptor.Chunks.Select(p_Chunk =>
                {
                    var (s_File, s_Offset, s_Size, _) = Store(p_Chunk.Value).Data;
                    return new TocChunk(p_Chunk.Key, s_File.NamingOperation, s_File, s_Offset, s_Size);
                }).ToArray(),
            };
        }

        var s_TocData = new MemoryStream();
        using (var s_TocWriter = new RimeWriter(s_TocData, Endianness.BigEndian))
        using (var s_SbWriter = new RimeWriter(p_OutputSbStream, Endianness.BigEndian, false))
            s_Toc.Serialize(s_TocWriter, m_Format.Packing, m_Format.HasSb ? s_SbWriter : null);

        using (var s_Writer = new RimeWriter(p_OutputTocStream, p_ShouldDispose: false))
            FileObfuscation.Serialize(s_Writer, s_TocData.ToArray());

        s_Layout.AddSuperbundle(p_Descriptor.SuperbundleName, s_Output.Package);
        if (s_Layout.ListsCasFiles)
            s_Layout.AddCasFiles(m_Writer.Files);
        s_Layout.Write(s_LayoutPath);

        m_Warnings.Add($"{m_References} entries stay where the game has them, {m_New} are in new cas files.");
    }

    /// <summary>The first number no cas file of the package has, not even one that isn't installed, if the game lists them.</summary>
    private static byte FindFreeNumber(CasOutput p_Output, string p_Root, LayoutUpdate p_Layout, CasFileId p_Package)
    {
        var s_Used = new[] { p_Output.GamePath, p_Output.OutputPath }.Select(p_Path => Path.Join(p_Path, p_Root, p_Output.Package)).Where(Directory.Exists)
            .SelectMany(p_Folder => Directory.EnumerateFiles(p_Folder, "cas_*.cas"))
            .Select(p_File => int.TryParse(Path.GetFileNameWithoutExtension(p_File)["cas_".Length..], out var s_Number) ? s_Number : 0)
            .Concat(p_Layout.CasFiles.Where(p_File => p_File with { Number = 0 } == p_Package).Select(p_File => (int)p_File.Number));

        var s_Free = s_Used.Append(0).Max() + 1;
        return s_Free <= byte.MaxValue ? (byte)s_Free : throw new InvalidOperationException($"The install package '{p_Output.Package}' has no room for more cas files.");
    }

    /// <param name="p_Position">Where in the sb file the plan will be, if there is one.</param>
    private LoadPlan Write(BundleDescriptor p_Bundle, long p_Position)
    {
        if (p_Bundle.Dbx.Count > 0)
            throw new NotSupportedException($"The bundle '{p_Bundle.BundleName}' has dbx entries, which can't be written for this game.");

        var s_Places = new List<StoredData>();

        var s_Partitions = p_Bundle.Partitions.Select(p_Partition =>
        {
            var (s_Data, s_Size) = Store(p_Partition.Value);
            s_Places.Add(s_Data);
            return new PartitionEntry(p_Partition.Key, default, s_Size, s_Data.Hash);
        }).ToArray();

        var s_Resources = p_Bundle.Resources.Select(p_Resource =>
        {
            var (s_Data, s_Size) = Store(p_Resource.Value);
            s_Places.Add(s_Data);
            return new ResourceEntry(p_Resource.Key, default, s_Size, s_Data.Hash, p_Resource.Value.GetResourceType(), GetMeta(p_Resource.Key, p_Resource.Value), p_Resource.Value.GetId(p_Resource.Key));
        }).ToArray();

        var s_Chunks = p_Bundle.Chunks.Select(p_Chunk =>
        {
            var (s_Data, s_Offset, s_Size) = StoreChunk(p_Chunk.Value);
            s_Places.Add(s_Data);
            return new ChunkEntry(p_Chunk.Key, s_Offset, default, s_Size, s_Data.Hash, GetMeta(p_Chunk.Key, p_Chunk.Value));
        }).ToArray();

        var s_Manifest = new BundleManifest(p_Bundle.BundleName, "", m_Format.ManifestType, m_Format.ManifestEndianness, s_Partitions, s_Resources, s_Chunks);

        if (m_Format.HasInlineManifests)
            return new LoadPlan { Header = m_Format.PlanHeader, Manifest = Write(s_Manifest, p_Position + LoadPlan.GetHeaderSize(m_Format.PlanHeader)), Entries = Plan(s_Places) };

        var s_Stored = m_Writer.Add(Write(s_Manifest, 0));
        var s_Entries = Plan([s_Stored, .. s_Places]);
        s_Entries[0] = s_Entries[0] with { Operation = s_Entries[0].Operation | m_Format.ManifestOperation };
        return new LoadPlan { Header = m_Format.PlanHeader, Entries = s_Entries };
    }

    private static byte[] Write(BundleManifest p_Manifest, long p_Position)
    {
        const int c_Alignment = 16;
        var s_Start = (int)(p_Position % c_Alignment);
        var s_Stream = new MemoryStream();
        using (var s_Writer = new RimeWriter(s_Stream))
        {
            s_Writer.Write(new byte[s_Start]);
            p_Manifest.Serialize(s_Writer);
        }

        return s_Stream.ToArray()[s_Start..];
    }

    private static LoadPlanEntry[] Plan(IReadOnlyList<StoredData> p_Places) => p_Places.Select((p_Place, p_Index) => new LoadPlanEntry(
        p_Index > 0 && p_Places[p_Index - 1].File == p_Place.File ? LoadOperation.None : p_Place.File.NamingOperation, p_Place.File, p_Place.Offset, p_Place.Size)).ToArray();

    /// <summary>Where an object is stored, now if it isn't of the game, and its size when it is read.</summary>
    private (StoredData Data, uint Size) Store(IReadableObject p_Object)
    {
        if (TryFind(p_Object, out var s_Found))
            return (s_Found, (uint)p_Object.GetSize());

        var s_Data = p_Object.ReadAll();
        ++m_New;
        return (m_Writer.AddPacked(s_Data), (uint)s_Data.Length);
    }

    private (StoredData Data, uint Offset, uint Size) StoreChunk(IChunkObject p_Chunk)
    {
        if (TryFind(p_Chunk, out var s_Found))
            return (s_Found, p_Chunk.GetLogicalOffset(), p_Chunk.GetLogicalSize());

        var s_Data = p_Chunk.ReadAll();
        var s_Offset = p_Chunk.GetLogicalOffset();
        var s_Size = p_Chunk.GetLogicalSize();
        ++m_New;

        // Part of a chunk is stored from its offset on. Older games start at the block that is in; anything else is a whole chunk.
        if (s_Offset != 0 && s_Data.Length == s_Size)
            return (m_Writer.AddPacked(s_Data), s_Offset, s_Size);
        if (s_Offset != 0 && s_Data.Length == (s_Offset & c_BlockMask) + (long)s_Size)
            return (m_Writer.AddPacked(s_Data.AsSpan((int)(s_Offset & c_BlockMask))), s_Offset, s_Size);
        return (m_Writer.AddPacked(s_Data), 0, (uint)s_Data.Length);
    }

    /// <summary>Finds where the game itself has an object that was mounted from it.</summary>
    private bool TryFind(IReadableObject p_Object, out StoredData p_Data)
    {
        p_Data = default;
        if (p_Object is not ObjectVariant { Stored: { } s_Entry } || s_Entry.Location.Size == 0 || !m_Storage.TryGetId(s_Entry.Location.Path, out var s_File))
            return false;

        ++m_References;
        p_Data = new StoredData(s_File, s_Entry.Location.Offset, s_Entry.Location.Size, s_Entry.Hash ?? HashStored(s_Entry.Location));
        return true;
    }

    private static Sha1 HashStored(CasLocation p_Location)
    {
        using var s_Reader = CasStorage.Open(p_Location);
        return Sha1.FromData(s_Reader.ReadBytes((int)p_Location.Size));
    }

    private static byte[] GetMeta(string p_Name, IResourceObject p_Resource)
    {
        if (!p_Resource.TryGetMeta(out var s_Meta) || s_Meta.Length == 0)
            return new byte[c_MetaSize];

        return s_Meta.Length == c_MetaSize ? s_Meta : throw new InvalidDataException($"The meta of resource '{p_Name}' has {s_Meta.Length} bytes instead of {c_MetaSize}.");
    }

    private ChunkMeta GetMeta(GUID p_Id, IChunkObject p_Chunk)
    {
        var s_Meta = p_Chunk.TryGetMeta(out var s_Object) && ChunkMeta.TryRead(s_Object, out var s_Read)
            ? s_Read
            : ChunkMeta.Create(p_Chunk.GetAssetNameHash() ?? 0, false);

        // No asset at all is the same in any game
        if (s_Meta.Hash is 0 or 0L)
            return ChunkMeta.Create(0, m_Format.HasLongHashes ?? false) with { Payload = s_Meta.Payload };

        return m_Format.HasLongHashes == null || s_Meta.Hash is long == m_Format.HasLongHashes ? s_Meta : throw new NotSupportedException($"The chunk {p_Id} names its asset by a hash of {(s_Meta.Hash is long ? 64 : 32)} bits, which this game doesn't use.");
    }
}
