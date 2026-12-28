using System.Text;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Frostbite2021_1.Frostbite.Cas;
using RimeLib.Content.Frostbite2021_1.Frostbite.Sb;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2021_1.Frostbite.Bundles;

public sealed record PartitionEntry(string Name, uint Size, Sha1 Hash, CasLocation Location);

public sealed record ResourceEntry(string Name, uint Size, Sha1 Hash, CasLocation Location, ResourceType Type, byte[] Meta, ResourceRef Id);

/// <summary>
/// A chunk, or the part of it the bundle needs: then it starts at the logical offset, and only the whole chunk its superbundle
/// lists matches the hash. Hashes are of the data as it is stored.
/// </summary>
public sealed record ChunkEntry(GUID Id, uint LogicalOffset, uint LogicalSize, Sha1 Hash, CasLocation Location, ChunkMeta Meta);

/// <summary>The hash of the asset a chunk belongs to and, where there is more to say, a payload.</summary>
public readonly record struct ChunkMeta(int AssetNameHash, DbObject? Payload)
{
    private const string c_Hash = "h32";
    private const string c_Payload = "meta";

    internal static ChunkMeta Read(DbObject p_Object)
    {
        var s_Payload = p_Object.TryGetElement(c_Payload, out var s_Element) ? (DbObject)s_Element.Value : null;
        return new ChunkMeta((int)p_Object[c_Hash].Value, s_Payload is { Count: > 0 } ? s_Payload : null);
    }

    public DbObject ToDbObject()
    {
        var s_Object = new DbObject();
        s_Object.AddElement(new DbObjectElement(c_Hash, AssetNameHash));
        s_Object.AddElement(new DbObjectElement(c_Payload, Payload ?? new DbObject(), false));
        return s_Object;
    }
}

/// <summary>What a bundle holds: partitions, resources and chunks, each with its place in the cas files.</summary>
public sealed class BundleManifest
{
    private const uint c_Magic = 0x9D798ED6;

    public string Name { get; }
    public string Superbundle { get; }

    public PartitionEntry[] Partitions { get; }
    public ResourceEntry[] Resources { get; }
    public ChunkEntry[] Chunks { get; }

    internal bool Mounted { get; set; }

    /// <param name="p_Reader">The bundle's manifest.</param>
    /// <param name="p_Info">The bundle in its toc, whose entries are in the manifest's order.</param>
    /// <param name="p_Superbundle">The superbundle the toc belongs to.</param>
    internal BundleManifest(RimeReader p_Reader, BundleInfo p_Info, string p_Superbundle)
    {
        Name = p_Info.Name;
        Superbundle = p_Superbundle;

        p_Reader.ReadUInt32(); // Size, big endian; offsets count from behind it
        var s_Start = p_Reader.Position;

        if (p_Reader.ReadUInt32() != c_Magic)
            throw new InvalidDataException($"The manifest of bundle '{Name}' has an unknown format.");

        var s_Count = p_Reader.ReadInt32();
        Partitions = new PartitionEntry[p_Reader.ReadInt32()];
        Resources = new ResourceEntry[p_Reader.ReadInt32()];
        Chunks = new ChunkEntry[p_Reader.ReadInt32()];
        var s_NamesOffset = p_Reader.ReadUInt32();
        var s_ChunkMetaOffset = p_Reader.ReadUInt32();
        var s_ChunkMetaSize = p_Reader.ReadInt32();

        if (s_Count != Partitions.Length + Resources.Length + Chunks.Length || s_Count != p_Info.Entries.Length)
            throw new InvalidDataException($"The manifest of bundle '{Name}' has {s_Count} entries, its toc {p_Info.Entries.Length}.");

        if (s_Count == 0)
            return;

        var s_Hashes = new Sha1[s_Count];
        for (var i = 0; i < s_Count; ++i)
            s_Hashes[i] = new Sha1(p_Reader);

        var s_Named = new (uint Name, uint Size)[Partitions.Length + Resources.Length];
        for (var i = 0; i < s_Named.Length; ++i)
            s_Named[i] = (p_Reader.ReadUInt32(), p_Reader.ReadUInt32());

        var s_Types = new ResourceType[Resources.Length];
        for (var i = 0; i < s_Types.Length; ++i)
            s_Types[i] = (ResourceType)p_Reader.ReadUInt32();

        var s_Metas = new byte[Resources.Length][];
        for (var i = 0; i < s_Metas.Length; ++i)
            s_Metas[i] = p_Reader.ReadBytes(16);

        var s_Ids = new ResourceRef[Resources.Length];
        for (var i = 0; i < s_Ids.Length; ++i)
            s_Ids[i] = new ResourceRef(p_Reader.ReadUInt64());

        var s_ChunkIds = new (GUID Id, uint Offset, uint Size)[Chunks.Length];
        for (var i = 0; i < s_ChunkIds.Length; ++i)
            s_ChunkIds[i] = (new GUID(p_Reader), p_Reader.ReadUInt32(), p_Reader.ReadUInt32());

        p_Reader.Seek(s_Start + s_NamesOffset, SeekOrigin.Begin);
        var s_Names = p_Reader.ReadBytes((int)((s_ChunkMetaSize > 0 ? s_Start + s_ChunkMetaOffset : p_Reader.Length) - p_Reader.Position));

        for (var i = 0; i < Partitions.Length; ++i)
            Partitions[i] = new PartitionEntry(ReadName(s_Names, s_Named[i].Name), s_Named[i].Size, s_Hashes[i], p_Info.Entries[i]);

        for (var i = 0; i < Resources.Length; ++i)
        {
            var s_Index = Partitions.Length + i;
            Resources[i] = new ResourceEntry(ReadName(s_Names, s_Named[s_Index].Name), s_Named[s_Index].Size, s_Hashes[s_Index], p_Info.Entries[s_Index],
                s_Types[i], s_Metas[i], s_Ids[i]);
        }

        var s_ChunkMeta = ReadChunkMeta(p_Reader, s_Start + s_ChunkMetaOffset, s_ChunkMetaSize);

        if (s_ChunkMeta.Length != Chunks.Length)
            throw new InvalidDataException($"The manifest of bundle '{Name}' has {Chunks.Length} chunks but {s_ChunkMeta.Length} chunk metas.");

        for (var i = 0; i < Chunks.Length; ++i)
        {
            var s_Index = s_Named.Length + i;
            Chunks[i] = new ChunkEntry(s_ChunkIds[i].Id, s_ChunkIds[i].Offset, s_ChunkIds[i].Size, s_Hashes[s_Index], p_Info.Entries[s_Index], s_ChunkMeta[i]);
        }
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

        p_Reader.Seek(p_Offset, SeekOrigin.Begin);
        var s_List = (DbObject)new DbObject(p_Reader, p_Size)[0].Value;
        return s_List.Select(p_Element => ChunkMeta.Read((DbObject)p_Element.Value)).ToArray();
    }
}
