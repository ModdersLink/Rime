using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite2013_2.Frostbite.Bundles;
using RimeLib.Content.Frostbite2013_2.Frostbite.Chunks;
using RimeLib.Content.Frostbite2013_2.Mounting;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Codec;
using RimeLib.Frostbite.Db;
using RimeLib.IO;

namespace RimeLib.Content.Frostbite2013_2.Building;

/// <summary>
/// The manifest of a bundle in a cas superbundle. Content mounted from the game's cas bundles is
/// copied as a reference to its catalog entry (with the patch base and delta, if patched); anything
/// else is stored inline as codec blocks, a chunk raw unless its guid carries the compression flag.
/// </summary>
public class CasBundleManifestBuilder
{
    private readonly BundleDescriptor m_Descriptor;

    /// <summary>How many entries are references to the game's catalogs, and how many inline.</summary>
    public int References { get; private set; }

    public int Inline { get; private set; }

    /// <summary>Store patched entries (a cas patch type set: their hash names the patched result, which is in no
    /// catalog, rebuilt from a base and a delta only in the patch layer) inline, read back whole, so a bundle in a
    /// base-layer superbundle can use them.</summary>
    public static bool InlinePatched { get; set; }

    /// <summary>The zlib level inline data is packed at: 9 (the default) is smallest; 1 is many times faster, for
    /// builds repeated while iterating.</summary>
    public static int InlineLevel { get; set; } = 9;

    /// <summary>Whether a catalog reference may stay a reference (null: always). A superbundle in the base layer reads only
    /// the base catalogs, so content only the patch catalogs hold must go inline.</summary>
    public static Func<Sha1, bool>? CanReference { get; set; }

    private static bool Keep(IPatchableEntry p_Entry, Sha1 p_Hash) =>
        !(InlinePatched && p_Entry.CasPatchType is > 0) && (CanReference == null || CanReference(p_Hash));

    public CasBundleManifestBuilder(BundleDescriptor p_Descriptor)
    {
        m_Descriptor = p_Descriptor;
    }

    private static IReadableObject Resolve(IReadableObject p_Object) => p_Object is ObjectVariant s_Variant ? s_Variant.GetReadable() : p_Object;

    /// <summary>The entry a mounted cas object came from, and its inline data if it had any.</summary>
    private static (IPatchableEntry Entry, byte[]? Inline)? Source(IReadableObject p_Object) => Resolve(p_Object) switch
    {
        CatalogReadable { Entry: { } s_Entry } => (s_Entry, null),
        InlineReadable { Entry: { } s_Entry } s_Inline => (s_Entry, s_Inline.GetCompressedData()),
        _ => null,
    };

    private static byte[] ReadAll(IReadableObject p_Object)
    {
        using var s_Reader = p_Object.GetReader();
        var s_Bytes = new MemoryStream();
        s_Reader.CopyTo(s_Bytes);
        return s_Bytes.ToArray();
    }

    /// <summary>The bytes in the codec blocks a compressed cas payload is stored in.</summary>
    private static byte[] Encode(byte[] p_Raw, CodecMethod p_Method = CodecMethod.Zlib)
    {
        // A long-running build inlines the same big payloads build after build (a level's shader
        // database: ~1 s of deflate each time); kept by content, method and level. Small payloads aren't worth the hash.
        if (p_Raw.Length < EncodeCacheMinBytes) return EncodeUncached(p_Raw, p_Method);
        var s_Key = $"{Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(p_Raw))}:{p_Raw.Length}:{p_Method}:{InlineLevel}";
        if (s_EncodeCache.TryGetValue(s_Key, out var s_Hit)) return s_Hit;
        var s_Encoded = EncodeUncached(p_Raw, p_Method);
        lock (s_EncodeCache)
        {
            if (System.Threading.Interlocked.Add(ref s_EncodeCacheBytes, s_Encoded.Length) > EncodeCacheMaxBytes)
            {
                s_EncodeCache.Clear();
                s_EncodeCacheBytes = s_Encoded.Length;
            }
            s_EncodeCache[s_Key] = s_Encoded;
        }
        return s_Encoded;
    }

    private const int EncodeCacheMinBytes = 64 * 1024;
    private const long EncodeCacheMaxBytes = 1L << 30;
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, byte[]> s_EncodeCache = new();
    private static long s_EncodeCacheBytes;

    // The game's own entries that go inline (patched ones, ones only the patch catalogs hold): read (a patched one
    // replays its bundle's patch) and compressed once per process, by the entry - the game's data never changes and a
    // level build inlines the same ones every time. Bounded: dropped whole past the budget.
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, (byte[] Stored, int RawLength, Sha1 Hash)> s_GameInline = new();
    private static long s_GameInlineBytes;
    private const long GameInlineMaxBytes = 512L << 20;

    /// <summary>What identifies a mounted game entry's bytes (null: not a game entry).</summary>
    private static string? GameKey(IReadableObject p_Object) => Source(p_Object) is ({ } s_Entry, var s_Inline) ? s_Entry switch
    {
        CasBundle.Ebx e => $"ebx:{e.Hash}:{e.Size}:{e.OriginalSize}:{e.CasPatchType}:{e.BaseHash}:{e.DeltaIndex}:{e.DeltaHash}:{s_Inline != null}",
        CasBundle.Resource r => $"res:{r.Hash}:{r.Size}:{r.OriginalSize}:{r.CasPatchType}:{r.BaseHash}:{r.DeltaIndex}:{r.DeltaHash}:{s_Inline != null}",
        CasBundle.Chunk c => $"chunk:{c.Id}:{c.Hash}:{c.Size}:{c.RangeStart}:{c.RangeEnd}:{c.LogicalOffset}:{c.LogicalSize}:{c.CasPatchType}:{c.BaseHash}:{c.DeltaIndex}:{c.DeltaHash}:{s_Inline != null}",
        _ => null,
    } : null;

    /// <summary>An object's payload as stored inline (codec blocks), its raw length and the stored bytes' sha1.</summary>
    private static (byte[] Stored, int RawLength, Sha1 Hash) Inlined(IReadableObject p_Object, CodecMethod p_Method)
    {
        var s_Key = GameKey(p_Object) is { } s_Game ? $"{s_Game}:{p_Method}:{InlineLevel}" : null;
        if (s_Key != null && s_GameInline.TryGetValue(s_Key, out var s_Hit))
            return s_Hit;
        var s_Raw = ReadAll(p_Object);
        var s_Stored = Encode(s_Raw, p_Method);
        var s_Result = (s_Stored, s_Raw.Length, Sha1.FromData(s_Stored));
        if (s_Key != null)
        {
            if (System.Threading.Interlocked.Add(ref s_GameInlineBytes, s_Stored.Length) > GameInlineMaxBytes)
            {
                s_GameInline.Clear();
                System.Threading.Interlocked.Exchange(ref s_GameInlineBytes, s_Stored.Length);
            }
            s_GameInline[s_Key] = s_Result;
        }
        return s_Result;
    }

    private static byte[] EncodeUncached(byte[] p_Raw, CodecMethod p_Method)
    {
        var s_Stream = new MemoryStream();
        using (var s_Writer = new CodecRimeWriter(s_Stream, new CodecSettings { Method = p_Method, Level = InlineLevel }))
            s_Writer.Write(p_Raw);
        return s_Stream.ToArray();
    }

    /// <summary>Optional chunk order per bundle (by bundle name): chunks it ranks first, in its order, then the rest as
    /// added.</summary>
    public static Func<string, GUID, int?>? ChunkRank { get; set; }

    public CasBundle GetBundle()
    {
        var s_Rank = ChunkRank;
        var s_Chunks = s_Rank == null ? m_Descriptor.Chunks.ToList()
            : m_Descriptor.Chunks.Select((p_C, i) => (p_C, i)).OrderBy(x => s_Rank(m_Descriptor.BundleName, x.p_C.Key) ?? int.MaxValue).ThenBy(x => x.i).Select(x => x.p_C).ToList();
        var s_Bundle = new CasBundle
        {
            Path = m_Descriptor.BundleName,
            EbxEntries = m_Descriptor.Partitions.Select(p_P => Ebx(p_P.Key, p_P.Value)).ToArray(),
            ResourceEntries = m_Descriptor.Resources.Select(p_R => Resource(p_R.Key, p_R.Value)).ToArray(),
            // A bundle without chunks has neither list.
            ChunkEntries = s_Chunks.Count == 0 ? null : s_Chunks.Select(p_C => Chunk(p_C.Key, p_C.Value)).ToArray(),
            ChunkMeta = s_Chunks.Count == 0 ? null : UniqueTextureMeta(s_Chunks.Select(p_C => ChunkMeta(p_C.Value))).ToArray(),
        };

        // The bytes the bundle reads from cas: dbxTotalSize those of its resources and chunks (a
        // ranged chunk counts its range), totalSize those and its EBX. Measured exact on every
        // bundle of mp_siege.
        s_Bundle.DbxTotalSize = s_Bundle.ResourceEntries.Sum(p_R => p_R.Size)
            + (s_Bundle.ChunkEntries ?? Array.Empty<CasBundle.Chunk>()).Sum(p_C => p_C.RangeStart is { } s_Start && p_C.RangeEnd is { } s_End ? s_End - s_Start : p_C.Size);
        s_Bundle.TotalSize = s_Bundle.EbxEntries.Sum(p_E => p_E.Size) + s_Bundle.DbxTotalSize.Value;
        return s_Bundle;
    }

    private CasBundle.Ebx Ebx(string p_Name, IReadableObject p_Object)
    {
        if (Source(p_Object) is ({ } s_Entry, var s_Inline) && s_Entry is CasBundle.Ebx s_Ebx && Keep(s_Entry, s_Ebx.Hash))
        {
            Count(s_Inline);
            return new CasBundle.Ebx
            {
                Name = p_Name,
                Hash = s_Ebx.Hash,
                Size = s_Ebx.Size,
                OriginalSize = s_Ebx.OriginalSize,
                InlineData = s_Inline,
                CasPatchType = s_Ebx.CasPatchType,
                BaseHash = s_Ebx.BaseHash,
                DeltaIndex = s_Ebx.DeltaIndex,
                DeltaHash = s_Ebx.DeltaHash,
            };
        }

        var (s_Stored, s_RawLength, s_Hash) = Inlined(p_Object, CodecMethod.Zlib);
        Count(s_Stored);
        return new CasBundle.Ebx { Name = p_Name, Hash = s_Hash, Size = s_Stored.Length, OriginalSize = s_RawLength, InlineData = s_Stored };
    }

    private CasBundle.Resource Resource(string p_Name, IResourceObject p_Object)
    {
        if (Source(p_Object) is ({ } s_Entry, var s_Inline) && s_Entry is CasBundle.Resource s_Resource && Keep(s_Entry, s_Resource.Hash))
        {
            Count(s_Inline);
            return new CasBundle.Resource
            {
                Name = p_Name,
                Hash = s_Resource.Hash,
                Size = s_Resource.Size,
                OriginalSize = s_Resource.OriginalSize,
                ResourceType = s_Resource.ResourceType,
                Meta = s_Resource.Meta,
                ResourceIdInt = s_Resource.ResourceIdInt,
                InlineData = s_Inline,
                CasPatchType = s_Resource.CasPatchType,
                BaseHash = s_Resource.BaseHash,
                DeltaIndex = s_Resource.DeltaIndex,
                DeltaHash = s_Resource.DeltaHash,
            };
        }

        var (s_Stored, s_RawLength, s_Hash) = Inlined(p_Object, CodecMethod.Zlib);
        Count(s_Stored);
        return new CasBundle.Resource
        {
            Name = p_Name,
            Hash = s_Hash,
            Size = s_Stored.Length,
            OriginalSize = s_RawLength,
            ResourceType = (int)p_Object.GetResourceType(),
            Meta = p_Object.TryGetMeta(out var s_Meta) ? s_Meta : Array.Empty<byte>(),
            ResourceIdInt = (long)p_Object.GetId(p_Name).Id,
            InlineData = s_Stored,
        };
    }

    private CasBundle.Chunk Chunk(GUID p_Id, IChunkObject p_Object)
    {
        if (Source(p_Object) is ({ } s_Entry, var s_Inline) && s_Entry is CasBundle.Chunk s_Chunk && Keep(s_Entry, s_Chunk.Hash))
        {
            Count(s_Inline);
            return new CasBundle.Chunk
            {
                Id = p_Id,
                Hash = s_Chunk.Hash,
                Size = s_Chunk.Size,
                RangeStart = s_Chunk.RangeStart,
                RangeEnd = s_Chunk.RangeEnd,
                LogicalOffset = s_Chunk.LogicalOffset,
                LogicalSize = s_Chunk.LogicalSize,
                InlineData = s_Inline,
                CasPatchType = s_Chunk.CasPatchType,
                BaseHash = s_Chunk.BaseHash,
                DeltaIndex = s_Chunk.DeltaIndex,
                DeltaHash = s_Chunk.DeltaHash,
            };
        }

        // Always codec blocks; the guid's compression flag (data4[7] & 1) picks which. Unflagged chunks are
        // uncompressed 0x10000-byte segments, each behind an 8-byte header: the loader addresses them by a fixed
        // 0x10008 stride
        // and the game's own copies are so (73ddcc80-...-58ac: 0x17748 bytes as two "none" blocks, 0x17758 stored).
        // Raw bytes are read as block headers, putting every chunk after them out of step.
        var (s_Stored, s_RawLength, s_Hash) = Inlined(p_Object, p_Id.HasCompressionFlag() ? CodecMethod.Zlib : CodecMethod.None);
        Count(s_Stored);
        // A slice of a chunk (a texture's tail mips, firstMip on: the bundle copy starts at a later mip) keeps its logical
        // range: its bytes start at the 64 KiB block holding the logical offset, and the engine reads
        // logicalOffset % 0x10000 + logicalSize of them. Shipped as offset 0, a texture whose chunk
        // meta forces those mips waits for a range the bundle never delivers, and the level load with it.
        // Only when the bytes read are that slice: a cas chunk copied inline reads as the whole chunk from offset 0 (its
        // catalog entry, the range not applied), and is shipped as such.
        var s_LogicalOffset = p_Object.GetLogicalOffset();
        var s_IsSlice = s_LogicalOffset != 0 && s_RawLength == (s_LogicalOffset & 0xFFFF) + (long)p_Object.GetLogicalSize();
        return new CasBundle.Chunk
        {
            Id = p_Id,
            Hash = s_Hash,
            Size = s_Stored.Length,
            LogicalOffset = s_IsSlice ? s_LogicalOffset : 0,
            LogicalSize = s_IsSlice ? p_Object.GetLogicalSize() : (uint)s_RawLength,
            InlineData = s_Stored,
        };
    }

    /// <summary>The bundle's chunk meta is a table the engine looks up by name hash: a texture finds its firstMip
    /// there, and stops with "appears more than once" when its hash is there twice (two chunks reached for one texture,
    /// e.g. through a mesh's variation entries and the texture itself). The first texture entry for a hash is kept;
    /// a later one keeps its slot with no name.</summary>
    private static IEnumerable<ChunkEntry.ChunkMetaEntry> UniqueTextureMeta(IEnumerable<ChunkEntry.ChunkMetaEntry> p_Meta)
    {
        var s_Seen = new HashSet<int>();
        foreach (var s_Entry in p_Meta)
        {
            if (s_Entry.Payload?.FirstMip != null && s_Entry.AssetNameHash != 0 && !s_Seen.Add(s_Entry.AssetNameHash))
                yield return new ChunkEntry.ChunkMetaEntry { AssetNameHash = 0 };
            else
                yield return s_Entry;
        }
    }

    private static ChunkEntry.ChunkMetaEntry ChunkMeta(IChunkObject p_Object)
    {
        if (p_Object.TryGetMeta(out var s_Meta))
            return DbObjectConverter.FromDbObject<ChunkEntry.ChunkMetaEntry>(s_Meta);

        // A texture's chunk is found by the asset name hash; without it the texture never streams in.
        return new ChunkEntry.ChunkMetaEntry { AssetNameHash = p_Object.GetAssetNameHash() ?? 0 };
    }

    private void Count(byte[]? p_Inline)
    {
        if (p_Inline == null)
            References++;
        else
            Inline++;
    }
}
