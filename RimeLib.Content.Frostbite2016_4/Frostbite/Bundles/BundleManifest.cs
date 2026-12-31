using System.Text;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Frostbite.Bundles;
using RimeLib.Content.Frostbite2016_4.Frostbite.Cas;
using RimeLib.Content.Frostbite2016_4.Frostbite.Sb;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.IO;
using RimeLib.IO.Conversion;

namespace RimeLib.Content.Frostbite2016_4.Frostbite.Bundles;

/// <summary>Data in a cas file. A chunk a superbundle lists itself has neither a size nor a hash there.</summary>
public record StoredEntry(CasLocation Location, uint? Size, Sha1? Hash);

public sealed record PartitionEntry(string Name, CasLocation Location, uint? Size, Sha1? Hash) : StoredEntry(Location, Size, Hash);

public sealed record ResourceEntry(string Name, CasLocation Location, uint? Size, Sha1? Hash, ResourceType Type, byte[] Meta, ResourceRef Id)
    : StoredEntry(Location, Size, Hash);

/// <summary>
/// A chunk, or the part of it the bundle needs: then it starts at the logical offset, and only the whole chunk its superbundle
/// lists matches the hash. Hashes are of the data as it is stored.
/// </summary>
public sealed record ChunkEntry(GUID Id, uint LogicalOffset, CasLocation Location, uint? Size, Sha1? Hash, ChunkMeta Meta) : StoredEntry(Location, Size, Hash);

/// <summary>The hash of the asset a chunk belongs to and, where there is more to say, a payload.</summary>
/// <param name="HashName">What the hash is called in the file.</param>
/// <param name="Hash">An int or, in later games, a long.</param>
public readonly record struct ChunkMeta(string HashName, object Hash, DbObject? Payload)
{
    private const string c_Hash = "h32";
    private const string c_LongHash = "h64";
    private const string c_Payload = "meta";

    /// <summary>The hash, if it is one of 32 bits.</summary>
    public int? AssetNameHash => Hash as int?;

    public static ChunkMeta Create(int p_Hash, bool p_IsLong) => p_IsLong ? new ChunkMeta(c_LongHash, (long)p_Hash, null) : new ChunkMeta(c_Hash, p_Hash, null);

    internal static ChunkMeta Read(DbObject p_Object) =>
        TryRead(p_Object, out var s_Meta) ? s_Meta : throw new InvalidDataException("A chunk has no hash of its asset.");

    internal static bool TryRead(DbObject p_Object, out ChunkMeta p_Meta)
    {
        var s_Payload = p_Object.TryGetElement(c_Payload, out var s_Element) ? (DbObject)s_Element.Value : null;

        foreach (var s_Name in new[] { c_Hash, c_LongHash })
        {
            if (p_Object.TryGetElement(s_Name, out var s_Hash))
            {
                p_Meta = new ChunkMeta(s_Name, s_Hash.Value, s_Payload is { Count: > 0 } ? s_Payload : null);
                return true;
            }
        }

        p_Meta = default;
        return false;
    }

    public DbObject ToDbObject()
    {
        var s_Object = new DbObject();
        s_Object.AddElement(Hash is long s_Long ? new DbObjectElement(HashName, s_Long) : new DbObjectElement(HashName, (int)Hash));
        s_Object.AddElement(new DbObjectElement(c_Payload, Payload ?? new DbObject(), false));
        return s_Object;
    }
}

/// <summary>What a bundle holds: partitions, resources and chunks, each with its place in the cas files.</summary>
public sealed class BundleManifest
{
    private const string c_ChunkMeta = "chunkMeta";
    private const int c_HashSize = 20;
    private const int c_MetaSize = 16;
    private const int c_Alignment = 16;

    /// <summary>The offset of the names in a manifest without entries, in little endian.</summary>
    private const uint c_NoNames = uint.MaxValue;

    public string Name { get; }
    public string Superbundle { get; }

    public ManifestHeader Header { get; }

    public PartitionEntry[] Partitions { get; }
    public ResourceEntry[] Resources { get; }
    public ChunkEntry[] Chunks { get; }

    internal bool Mounted { get; set; }

    /// <summary>The manifest of a new bundle. The places of its entries are left to its load plan, but it needs their sizes and hashes.</summary>
    public BundleManifest(string p_Name, string p_Superbundle, ManifestType p_Type, Endianness p_Endianness,
        PartitionEntry[] p_Partitions, ResourceEntry[] p_Resources, ChunkEntry[] p_Chunks)
    {
        Name = p_Name;
        Superbundle = p_Superbundle;
        Header = new ManifestHeader(p_Type, p_Endianness, (uint)p_Partitions.Length, (uint)p_Resources.Length, (uint)p_Chunks.Length, 0, 0, 0);
        Partitions = p_Partitions;
        Resources = p_Resources;
        Chunks = p_Chunks;
    }

    internal BundleManifest(BundleInfo p_Info, string p_Superbundle, EntryPool? p_Pool = null)
    {
        Name = p_Info.Name;
        Superbundle = p_Superbundle;

        using var s_Reader = p_Info.OpenManifest();
        s_Reader.Endianness = Endianness.BigEndian;
        s_Reader.ReadUInt32(); // Size; offsets count from behind it
        var s_Start = s_Reader.Position;

        Header = ManifestHeader.Read(s_Reader);
        Partitions = new PartitionEntry[Header.PartitionCount];
        Resources = new ResourceEntry[Header.ResourceCount];
        Chunks = new ChunkEntry[Header.ChunkCount];
        var s_Count = Header.EntryCount;

        if (s_Count == 0)
            return;

        var s_Hashes = new Sha1[s_Count];
        for (var i = 0; i < s_Count; ++i)
            s_Hashes[i] = new Sha1(s_Reader);

        var s_Locations = p_Info.Locate(s_Hashes);
        if (s_Locations.Length != s_Count)
            throw new InvalidDataException($"The manifest of bundle '{Name}' has {s_Count} entries, but {s_Locations.Length} places are listed.");

        var s_Named = new (uint Name, uint Size)[Partitions.Length + Resources.Length];
        for (var i = 0; i < s_Named.Length; ++i)
            s_Named[i] = (s_Reader.ReadUInt32(), s_Reader.ReadUInt32());

        var s_Types = new ResourceType[Resources.Length];
        for (var i = 0; i < s_Types.Length; ++i)
            s_Types[i] = (ResourceType)s_Reader.ReadUInt32();

        var s_Metas = new byte[Resources.Length][];
        for (var i = 0; i < s_Metas.Length; ++i)
            s_Metas[i] = s_Reader.ReadBytes(c_MetaSize);

        var s_Ids = new ResourceRef[Resources.Length];
        for (var i = 0; i < s_Ids.Length; ++i)
            s_Ids[i] = new ResourceRef(s_Reader.ReadUInt64());

        var s_ChunkIds = new (GUID Id, uint Offset, uint Size)[Chunks.Length];
        for (var i = 0; i < s_ChunkIds.Length; ++i)
            s_ChunkIds[i] = (new GUID(s_Reader), s_Reader.ReadUInt32(), s_Reader.ReadUInt32());

        s_Reader.Seek(s_Start + Header.NamesOffset, SeekOrigin.Begin);
        var s_Names = s_Reader.ReadBytes((int)(s_Reader.Length - s_Reader.Position));

        for (var i = 0; i < Partitions.Length; ++i)
        {
            var s_Entry = new PartitionEntry(ReadName(s_Names, s_Named[i].Name), s_Locations[i], s_Named[i].Size, s_Hashes[i]);
            Partitions[i] = p_Pool?.Share(s_Entry) ?? s_Entry;
        }

        for (var i = 0; i < Resources.Length; ++i)
        {
            var s_Index = Partitions.Length + i;
            var s_Entry = new ResourceEntry(ReadName(s_Names, s_Named[s_Index].Name), s_Locations[s_Index], s_Named[s_Index].Size, s_Hashes[s_Index],
                s_Types[i], s_Metas[i], s_Ids[i]);
            Resources[i] = p_Pool?.Share(s_Entry) ?? s_Entry;
        }

        var s_ChunkMeta = ReadChunkMeta(s_Reader, s_Start + Header.ChunkMetaOffset, Header.ChunkMetaSize);

        if (s_ChunkMeta.Length != Chunks.Length)
            throw new InvalidDataException($"The manifest of bundle '{Name}' has {Chunks.Length} chunks but {s_ChunkMeta.Length} chunk metas.");

        for (var i = 0; i < Chunks.Length; ++i)
        {
            var s_Index = s_Named.Length + i;
            var s_Entry = new ChunkEntry(s_ChunkIds[i].Id, s_ChunkIds[i].Offset, s_Locations[s_Index], s_ChunkIds[i].Size, s_Hashes[s_Index], s_ChunkMeta[i]);
            Chunks[i] = p_Pool?.Share(s_Entry) ?? s_Entry;
        }
    }

    /// <summary>
    /// Writes the manifest with its size in front. In big endian the names are behind the chunk metas, once each, and end where
    /// the file they are in is at a multiple of 16; in little endian they are in front of them, once for every entry.
    /// </summary>
    /// <param name="p_Writer">A writer at the position in the file the manifest is written for.</param>
    public void Serialize(RimeWriter p_Writer)
    {
        var s_IsBigEndian = Header.Endianness == Endianness.BigEndian;
        var s_Entries = ((IEnumerable<StoredEntry>)[.. Partitions, .. Resources, .. Chunks]).ToArray();

        var s_Names = new MemoryStream();
        var s_Known = new Dictionary<string, uint>();
        var s_NameOffsets = Partitions.Select(p_Entry => p_Entry.Name).Concat(Resources.Select(p_Entry => p_Entry.Name)).Select(p_Name =>
        {
            if (s_IsBigEndian && s_Known.TryGetValue(p_Name, out var s_Offset))
                return s_Offset;

            s_Offset = s_Known[p_Name] = (uint)s_Names.Position;
            s_Names.Write([.. Encoding.UTF8.GetBytes(p_Name), 0]);
            return s_Offset;
        }).ToArray();

        var s_ChunkMeta = WriteChunkMeta();
        var s_ListsEnd = (uint)(ManifestHeader.Size + s_Entries.Length * c_HashSize + s_NameOffsets.Length * 2 * sizeof(uint)
            + Resources.Length * (sizeof(uint) + c_MetaSize + sizeof(ulong)) + Chunks.Length * (GUID.SizeOf + 2 * sizeof(uint)));
        var s_MetaOffset = s_IsBigEndian ? s_ListsEnd : s_ListsEnd + (uint)s_Names.Length;
        var s_Size = s_ListsEnd + s_ChunkMeta.Length + s_Names.Length;

        if (s_IsBigEndian)
            s_Size += (c_Alignment - (p_Writer.Position + sizeof(uint) + s_Size) % c_Alignment) % c_Alignment;

        var s_End = p_Writer.Position + sizeof(uint) + s_Size;

        p_Writer.Endianness = Endianness.BigEndian;
        p_Writer.Write((uint)s_Size);
        (Header with
        {
            NamesOffset = s_IsBigEndian ? s_ListsEnd + (uint)s_ChunkMeta.Length : s_Entries.Length > 0 ? s_ListsEnd : c_NoNames,
            ChunkMetaOffset = Chunks.Length > 0 ? s_MetaOffset : 0,
            ChunkMetaSize = s_ChunkMeta.Length,
        }).Serialize(p_Writer);

        foreach (var s_Entry in s_Entries)
            (s_Entry.Hash ?? throw new InvalidDataException($"An entry of bundle '{Name}' has no hash.")).Serialize(p_Writer);

        for (var i = 0; i < s_NameOffsets.Length; ++i)
        {
            p_Writer.Write(s_NameOffsets[i]);
            p_Writer.Write(GetSize(s_Entries[i]));
        }

        foreach (var s_Resource in Resources)
            p_Writer.Write((uint)s_Resource.Type);
        foreach (var s_Resource in Resources)
            p_Writer.Write(s_Resource.Meta);
        foreach (var s_Resource in Resources)
            p_Writer.Write(s_Resource.Id.Id);

        foreach (var s_Chunk in Chunks)
        {
            s_Chunk.Id.Serialize(p_Writer);
            p_Writer.Write(s_Chunk.LogicalOffset);
            p_Writer.Write(GetSize(s_Chunk));
        }

        p_Writer.Write(s_IsBigEndian ? s_ChunkMeta : s_Names.ToArray());
        p_Writer.Write(s_IsBigEndian ? s_Names.ToArray() : s_ChunkMeta);
        p_Writer.Write(new byte[s_End - p_Writer.Position]);
    }

    private uint GetSize(StoredEntry p_Entry) => p_Entry.Size ?? throw new InvalidDataException($"An entry of bundle '{Name}' has no size.");

    private byte[] WriteChunkMeta()
    {
        if (Chunks.Length == 0)
            return [];

        var s_List = new DbObject();
        foreach (var s_Chunk in Chunks)
            s_List.AddElement(new DbObjectElement(s_Chunk.Meta.ToDbObject()));

        var s_Object = new DbObject();
        s_Object.AddElement(new DbObjectElement(c_ChunkMeta, s_List, true));
        return s_Object.Serialize();
    }

    private static string ReadName(byte[] p_Names, uint p_Offset)
    {
        var s_Name = p_Names.AsSpan((int)p_Offset);
        return Encoding.UTF8.GetString(s_Name[..s_Name.IndexOf((byte)0)]);
    }

    private static ChunkMeta[] ReadChunkMeta(RimeReader p_Reader, long p_Offset, int p_Size)
    {
        if (p_Size == 0)
            return [];

        p_Reader.Endianness = Endianness.LittleEndian;
        p_Reader.Seek(p_Offset, SeekOrigin.Begin);
        var s_List = (DbObject)new DbObject(p_Reader, p_Size)[0].Value;
        return s_List.Select(p_Element => ChunkMeta.Read((DbObject)p_Element.Value)).ToArray();
    }
}
