using RimeLib.Content.Building;
using RimeLib.Content.Frostbite2_0.Frostbite.Bundles;
using RimeLib.Content.Frostbite2_0.Frostbite.Chunks;
using RimeLib.Content.Frostbite2_0.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.IO;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace RimeLib.Content.Frostbite2_0.Building
{
    public class CasBundleManifestBuilder
    {
        protected CasBundle m_Header;

        protected BundleDescriptor m_Descriptor;

        // When set, a payload from a noncas source, a file or memory that the player's catalog already
        // holds is emitted as a bare sha1 ref. Everything else ships its frame verbatim as inline data.
        private readonly Func<Sha1, bool>? m_CatalogProbe;

        private readonly IReadOnlyDictionary<GUID, DbObject> m_TextureMeta;

        /// <param name="p_StoredFrames">The stored frames read so far: the bundles of a superbundle often carry the same content.</param>
        public CasBundleManifestBuilder(BundleDescriptor p_Descriptor, Func<Sha1, bool>? p_CatalogProbe,
            Dictionary<IReadableObject, StoredFrame> p_StoredFrames)
        {
            m_StoredFrameCache = p_StoredFrames;
            m_TextureMeta = TextureChunks.MissingMeta(p_Descriptor);
            m_Descriptor = p_Descriptor;
            m_CatalogProbe = p_CatalogProbe;
            m_Header = new CasBundle
            {
                Path = p_Descriptor.BundleName,
                ResourceEntries = new CasBundle.Resource[p_Descriptor.Resources.Count],
                EbxEntries = new CasBundle.Ebx[p_Descriptor.Partitions.Count],
                // A retail manifest without chunks has neither list (mp_subway's patch superbundle:
                // the 5 bundles without chunks).
                ChunkEntries = p_Descriptor.Chunks.Count == 0 ? null : new CasBundle.Chunk[p_Descriptor.Chunks.Count],
                ChunkMeta = p_Descriptor.Chunks.Count == 0 ? null : new ChunkEntry.ChunkMetaEntry[p_Descriptor.Chunks.Count],
            };
        }

        // A real cas bundle payload, inline data included, is stored in the compressed block format
        // and content-addressed by the sha1 of the compressed bytes. Inlining raw bytes with the
        // compression flag off makes the game misparse them.
        private readonly Dictionary<IReadableObject, (byte[] Data, Sha1 Hash)> m_CompressedCache = new();

        // EBX partitions are the exception: they are never zlib-compressed in a cas bundle, every real
        // EBX entry in the game has size == originalSize, and the noncas builder writes them raw too.
        // A compressed inline EBX makes the game treat the data as corrupt and refuse to start.
        private readonly Dictionary<IReadableObject, (byte[] Data, Sha1 Hash)> m_RawCache = new();

        private static bool IsFileBacked(IReadableObject p_Object)
        {
            return p_Object is not CatalogReadable
                && p_Object is not InlineReadable
                && p_Object is not ResourceEntry
                && p_Object is not EbxEntry
                && p_Object is not BundleChunkEntry
                && p_Object is not CasChunkEntry
                && p_Object is not SbChunkEntry;
        }

        // A source whose payload sits embedded in a mounted noncas superbundle or toc chunk. Their
        // manifest sha1 is not a usable catalog key, so they are content-addressed by their stored
        // frame instead. Emitting them as bare refs gives the engine something it can never fetch.
        private static bool IsNoncasMounted(IReadableObject p_Object)
        {
            return p_Object is ResourceEntry
                || p_Object is EbxEntry
                || p_Object is BundleChunkEntry
                || p_Object is SbChunkEntry;
        }

        // The stored frame of a noncas source: the original compressed blocks, or the raw window when
        // the source is uncompressed. Its sha1 is the same identity a catalog keys entries by. A catalog
        // hit becomes a bare ref without Inline, a miss ships the frame verbatim.
        public readonly record struct StoredFrame(long Size, Sha1 Hash, byte[]? Inline);

        private readonly Dictionary<IReadableObject, StoredFrame> m_StoredFrameCache;

        private static (byte[] Data, Sha1 Hash) GetCached(
            Dictionary<IReadableObject, (byte[] Data, Sha1 Hash)> p_Cache,
            IReadableObject p_Object,
            Func<IReadableObject, byte[]> p_Read)
        {
            if (p_Cache.TryGetValue(p_Object, out var s_Cached))
                return s_Cached;

            var s_Data = p_Read(p_Object);
            var s_Result = (s_Data, Sha1.FromData(s_Data));

            p_Cache[p_Object] = s_Result;
            return s_Result;
        }

        private StoredFrame GetStoredFrame(IReadableObject p_Object)
        {
            if (m_StoredFrameCache.TryGetValue(p_Object, out var s_Cached))
                return s_Cached;

            var s_Data = ReadStoredFrame(p_Object);
            var s_Hash = Sha1.FromData(s_Data);
            return m_StoredFrameCache[p_Object] = new StoredFrame(s_Data.Length, s_Hash, InlineUnlessInCatalog(s_Data, s_Hash));
        }

        private byte[]? InlineUnlessInCatalog(byte[] p_Data, Sha1 p_Hash) => m_CatalogProbe?.Invoke(p_Hash) == true ? null : p_Data;

        private static byte[] ReadStoredFrame(IReadableObject p_Object)
        {
            using var s_Reader = p_Object.GetReader();

            if (s_Reader is ZlibRimeReader s_SelfZlib)
                return s_SelfZlib.GetRawBytes();
            if (s_Reader.BaseStream is ZlibRimeReader s_Zlib)
                return s_Zlib.GetRawBytes();

            var s_Length = (int)(s_Reader.Length - s_Reader.Position);
            return s_Length > 0 ? s_Reader.ReadBytes(s_Length) : Array.Empty<byte>();
        }

        private (byte[] Data, Sha1 Hash) GetFileBackedCompressed(IReadableObject p_Object)
        {
            return GetCached(m_CompressedCache, p_Object, p_Source =>
            {
                return CompressBlocks(p_Source.ReadAll());
            });
        }

        private (byte[] Data, Sha1 Hash) GetFileBackedRaw(IReadableObject p_Object)
        {
            return GetCached(m_RawCache, p_Object, p_Source => p_Source.ReadAll());
        }

        // Compresses raw bytes into the zlib block payload format: a run of segments, each one a
        // big-endian uint32 original size, a big-endian uint32 compressed size and the deflate data.
        private static byte[] CompressBlocks(byte[] p_Raw)
        {
            using var s_Output = new MemoryStream();
            using var s_Writer = new RimeWriter(s_Output);
            SegmentCompressor.Run([p_Raw], p_Data => new MemoryStream(p_Data), (_, p_Segments) => BundleManifestBuilder.WriteCompressed(s_Writer, p_Segments!));

            return s_Output.ToArray();
        }

        long GetCompressedSize(IReadableObject p_Object)
        {
            if (p_Object is CatalogReadable s_Catalog) return s_Catalog.GetCompressedSize();
            if (p_Object is InlineReadable s_Inline) return s_Inline.GetCompressedSize();
            if (p_Object is ResourceEntry s_Resource) return s_Resource.PayloadSize;
            if (p_Object is EbxEntry s_Ebx) return s_Ebx.PayloadSize;
            if (p_Object is BundleChunkEntry s_Chunk) return s_Chunk.PayloadSize;
            if (p_Object is CasChunkEntry s_CasChunk) return s_CasChunk.PayloadSize;
            // File/memory-backed: the size is that of the compressed block payload.
            return GetFileBackedCompressed(p_Object).Data.Length;
        }

        Sha1 GetCompressedHash(IReadableObject p_Object)
        {
            if (p_Object is CatalogReadable s_Catalog) return s_Catalog.GetCompressedHash()!;
            if (p_Object is InlineReadable s_Inline) return s_Inline.GetCompressedHash()!;
            if (p_Object is ResourceEntry s_Resource) return s_Resource.Hash;
            if (p_Object is EbxEntry s_Ebx) return s_Ebx.Hash;
            if (p_Object is BundleChunkEntry s_Chunk) return s_Chunk.Hash;
            if (p_Object is CasChunkEntry s_CasChunk) return s_CasChunk.Hash;
            // File/memory-backed: the content address is the hash of the compressed payload.
            return GetFileBackedCompressed(p_Object).Hash;
        }

        byte[]? GetInlineData(IReadableObject p_Object)
        {
            if (p_Object is InlineReadable s_Inline) return s_Inline.GetCompressedData();
            // File-backed and memory-backed objects inline the compressed block payload, so the game
            // and Rime's own reader decompress it instead of misparsing it as raw.
            if (IsFileBacked(p_Object))
            {
                var (s_Data, s_Hash) = GetFileBackedCompressed(p_Object);
                return InlineUnlessInCatalog(s_Data, s_Hash);
            }
            return null;
        }

        // Helper to resolve the underlying IReadableObject from an IReadableObject that may be
        // wrapped inside an ObjectVariant, or may itself be a file/memory-backed reader.
        IReadableObject ResolveReadable(IReadableObject p_Object)
        {
            if (p_Object is ObjectVariant s_Variant) return s_Variant.GetReadable();
            return p_Object; // FileReader, ChunkFileReader, ResourceFileReader, MemoryObject, etc.
        }

        private void MoveInto(IPayloadStore p_Store)
        {
            foreach (var s_Entry in m_Header.ResourceEntries)
                s_Entry.InlineData = Move(s_Entry.Hash, s_Entry.InlineData);
            foreach (var s_Entry in m_Header.EbxEntries)
                s_Entry.InlineData = Move(s_Entry.Hash, s_Entry.InlineData);
            foreach (var s_Entry in m_Header.ChunkEntries ?? [])
                s_Entry.InlineData = Move(s_Entry.Hash, s_Entry.InlineData);

            byte[]? Move(Sha1 p_Hash, byte[]? p_Data)
            {
                if (p_Data != null)
                    p_Store.Add(p_Hash, p_Data);
                return null;
            }
        }

        /// <summary>
        /// The game loads a bundle in one pass. It never gets past a chunk of which the range is empty or
        /// ends in the middle of a compressed block, and reports nothing.
        /// </summary>
        private static void CheckRange(GUID p_Chunk, byte[]? p_Data, long p_Start, long p_End)
        {
            if (p_Data == null)
                return;

            if (p_Start >= p_End && p_Data.Length > 0)
                throw new InvalidDataException($"The range of the chunk {p_Chunk} is from {p_Start} to {p_End} of {p_Data.Length} bytes.");

            if (!p_Chunk.HasCompressionFlag())
                return;

            const int c_BlockHeader = 8;
            var s_At = p_Start;
            while (s_At + c_BlockHeader <= p_End)
                s_At += c_BlockHeader + BinaryPrimitives.ReadUInt32BigEndian(p_Data.AsSpan((int)s_At + 4));
            if (s_At != p_End)
                throw new InvalidDataException($"The range of the chunk {p_Chunk} ends at {p_End} of {p_Data.Length} bytes, and its last compressed block at {s_At}.");
        }

        /// <param name="p_Store">Takes the payloads that the manifest would embed.</param>
        public DbObject GetDbObject(IPayloadStore? p_Store = null)
        {
            for (var s_ResourceIndex = 0; s_ResourceIndex < m_Descriptor.Resources.Count; s_ResourceIndex++)
            {
                var s_ResourcePair = m_Descriptor.Resources.ElementAt(s_ResourceIndex);

                var s_ResourceName = s_ResourcePair.Key;
                var s_ResourceObject = s_ResourcePair.Value;

                // Resolve the underlying readable - supports both mounted ObjectVariant/ResourceVariant
                // and file/memory-backed objects (ResourceFileReader, MemoryResource, etc.)
                var s_Readable = ResolveReadable(s_ResourceObject);

                // The game stores 16 zero bytes for a resource that has no metadata.
                var s_ResourceMetadata = new byte[16];
                if (s_ResourceObject.TryGetMeta(out var s_MetaData) && s_MetaData is { Length: > 0 })
                    s_ResourceMetadata = s_MetaData;

                if (s_ResourceMetadata.Length != 16)
                    throw new InvalidDataException($"The metadata of resource '{s_ResourceName}' is {s_ResourceMetadata.Length} bytes, not 16.");

                long s_CompressedSize;
                Sha1 s_ResourceHash;
                byte[]? s_ResourceInline;

                if (IsNoncasMounted(s_Readable))
                {
                    (s_CompressedSize, s_ResourceHash, s_ResourceInline) = GetStoredFrame(s_Readable);
                }
                else
                {
                    s_CompressedSize = GetCompressedSize(s_Readable);
                    s_ResourceHash = GetCompressedHash(s_Readable);
                    s_ResourceInline = GetInlineData(s_Readable);
                }

                m_Header.ResourceEntries[s_ResourceIndex] = new CasBundle.Resource
                {
                    Name = s_ResourceName,
                    ResourceType = (int)s_ResourceObject.GetResourceType(),
                    Hash = s_ResourceHash,
                    Meta = s_ResourceMetadata,
                    Size = s_CompressedSize,
                    OriginalSize = s_Readable.GetSize(),
                    InlineData = s_ResourceInline
                };

                // Update the total size
                m_Header.TotalSize += s_CompressedSize;
            }

            // Write all of the entries for chunks
            for (var s_ChunkIndex = 0; s_ChunkIndex < m_Descriptor.Chunks.Count; s_ChunkIndex++)
            {
                var s_ChunkPair = m_Descriptor.Chunks.ElementAt(s_ChunkIndex);

                var s_ChunkId = s_ChunkPair.Key;
                var s_ChunkObject = s_ChunkPair.Value;

                var s_Readable = ResolveReadable(s_ChunkObject);

                var s_RangeStart = (int)s_ChunkObject.GetRangeStart();
                var s_RangeEnd = (int)s_ChunkObject.GetRangeEnd();
                var s_LogicalOffset = (int)s_ChunkObject.GetLogicalOffset();

                long s_ReadableSize;
                Sha1 s_ChunkHash;
                byte[]? s_ChunkInline;

                if (IsNoncasMounted(s_Readable))
                {
                    (s_ReadableSize, s_ChunkHash, s_ChunkInline) = GetStoredFrame(s_Readable);
                }
                else if (IsFileBacked(s_Readable) && !s_ChunkId.HasCompressionFlag())
                {
                    // A chunk signals compression only through the flag bit in its guid, with no
                    // size and originalSize pair like a resource has, so a compressed frame under an
                    // unflagged guid is consumed as raw bytes and the payload comes out corrupt. The
                    // noncas builder likewise compresses a chunk only when its guid is flagged.
                    var (s_Raw, s_RawHash) = GetFileBackedRaw(s_Readable);
                    s_ReadableSize = s_Raw.Length;
                    s_ChunkHash = s_RawHash;
                    s_ChunkInline = InlineUnlessInCatalog(s_Raw, s_RawHash);
                }
                else
                {
                    s_ReadableSize = GetCompressedSize(s_Readable);
                    s_ChunkHash = GetCompressedHash(s_Readable);
                    s_ChunkInline = GetInlineData(s_Readable);

                    // The bytes were compressed here, and can be more than those of the source, whose range says nothing about them.
                    if (IsFileBacked(s_Readable))
                        (s_RangeStart, s_RangeEnd) = (0, (int)s_ReadableSize);
                }

                // A non-cas bundle holds only the range of a chunk, which is counted from the start of the whole one. Here the
                // engine counts it from the start of the stored bytes, and waits forever for a range that they do not
                // reach. It places a compressed slice by the logical offset, and any other by the range's start, so the
                // latter keeps its place behind zeroes.
                if (s_RangeStart > 0 && s_RangeEnd > s_ReadableSize)
                {
                    var s_Slice = s_ChunkInline ?? ReadStoredFrame(s_Readable);
                    if (s_ChunkId.HasCompressionFlag())
                    {
                        s_RangeStart = 0;
                    }
                    else
                    {
                        var s_Placed = new byte[s_RangeStart + s_Slice.Length];
                        s_Slice.CopyTo(s_Placed, s_RangeStart);
                        s_Slice = s_Placed;
                    }

                    (s_ReadableSize, s_ChunkHash, s_ChunkInline) = (s_Slice.Length, Sha1.FromData(s_Slice), s_Slice);
                }

                s_RangeEnd = (int)System.Math.Min(s_RangeEnd, s_ReadableSize);
                CheckRange(s_ChunkId, s_ChunkInline, s_RangeStart, s_RangeEnd);

                // Copy the chunk meta if it exists
                if (m_TextureMeta.TryGetValue(s_ChunkId, out var s_MetaData) || s_ChunkObject.TryGetMeta(out s_MetaData))
                {
                    var s_DbObject = DbObjectConverter.FromDbObject<ChunkEntry.ChunkMetaEntry>(s_MetaData);
                    m_Header.ChunkMeta![s_ChunkIndex] = s_DbObject;
                }
                else
                {
                    // With no stored meta, fall back to the chunk's asset name hash the way the noncas
                    // builder does.
                    var s_Entry = new ChunkEntry.ChunkMetaEntry();
                    var s_NameHash = s_ChunkObject.GetAssetNameHash();
                    if (s_NameHash.HasValue)
                        s_Entry.AssetNameHash = s_NameHash.Value;
                    m_Header.ChunkMeta![s_ChunkIndex] = s_Entry;
                }

                // The game lists a chunk's range exactly when it is a texture's, i.e. its meta names a
                // first mip (all 6684 chunks of BF3's mp_subway). A slice needs it whatever its meta says.
                var s_ShouldWriteEntry = m_Header.ChunkMeta![s_ChunkIndex].Payload.FirstMip != null || s_RangeStart != 0 || s_LogicalOffset != 0;

                m_Header.ChunkEntries![s_ChunkIndex] = new CasBundle.Chunk
                {
                    Id = s_ChunkId,
                    Hash = s_ChunkHash,
                    Size = s_ReadableSize,
                    RangeStart = s_ShouldWriteEntry ? s_RangeStart : null,
                    RangeEnd = s_ShouldWriteEntry ? s_RangeEnd : null,
                    LogicalOffset = s_ShouldWriteEntry ? s_LogicalOffset : null,
                    InlineData = s_ChunkInline
                };

                // Update totalSize
                m_Header.TotalSize += s_ReadableSize;

                /*
                 * NOTE FOR FUTURE ME:
                 * Currently the serialization works, and Rime can at least read the cas superbundle, with the cas bundles
                 * with a chunk added to the bundle from existing CAS
                 * 
                 * This was mounted using the mount_standalone_sb
                 * 
                 * There are a few points that have to be investigated before this can be set as "working"
                 * 
                 * 1. Investigate why ChunkMeta != ChunkEntries for our built bundles, for whatever reason the above code in TryGetMeta returns null
                 * for certain chunks, that when loading *should* exist from retail bf3 bundles
                 * 
                 * 2. For the ebx entries, check if the OriginalSize == Size always, or if they differ and under what circumstances they differ
                 * and fix that in the serialization code
                 */
            }

            for (var s_PartitionIndex = 0; s_PartitionIndex < m_Descriptor.Partitions.Count; ++s_PartitionIndex)
            {
                var s_PartitionPair = m_Descriptor.Partitions.ElementAt(s_PartitionIndex);

                var s_PartitionName = s_PartitionPair.Key;
                var s_PartitionObject = s_PartitionPair.Value;

                var s_Readable = ResolveReadable(s_PartitionObject);

                long s_PartitionSize;
                long s_PartitionOriginalSize;
                Sha1 s_PartitionHash;
                byte[]? s_PartitionInline;

                if (IsFileBacked(s_Readable))
                {
                    // New or modified EBX is stored raw with size == originalSize, since the game
                    // never zlib-compresses EBX.
                    var (s_Raw, s_RawHash) = GetFileBackedRaw(s_Readable);
                    s_PartitionInline = InlineUnlessInCatalog(s_Raw, s_RawHash);
                    s_PartitionSize = s_Raw.Length;
                    s_PartitionOriginalSize = s_Raw.Length;
                    s_PartitionHash = s_RawHash;
                }
                else if (IsNoncasMounted(s_Readable))
                {
                    // Since EBX is stored raw, the stored frame of an embedded noncas partition is
                    // the raw partition itself.
                    (s_PartitionSize, s_PartitionHash, s_PartitionInline) = GetStoredFrame(s_Readable);
                    s_PartitionOriginalSize = s_Readable.GetSize();
                }
                else
                {
                    // Unchanged EBX keeps its existing catalog reference or inline data.
                    s_PartitionSize = GetCompressedSize(s_Readable);
                    s_PartitionOriginalSize = s_Readable.GetSize();
                    s_PartitionHash = GetCompressedHash(s_Readable);
                    s_PartitionInline = GetInlineData(s_Readable);
                }

                m_Header.EbxEntries[s_PartitionIndex] = new CasBundle.Ebx
                {
                    Name = s_PartitionName,
                    Size = s_PartitionSize,
                    OriginalSize = s_PartitionOriginalSize,
                    Hash = s_PartitionHash,
                    InlineData = s_PartitionInline
                };

                // Update totalSize
                m_Header.TotalSize += s_PartitionSize;
            }

            // Dbx entries, the editor's text form of the EBX, listed as the game's bundle lists them.
            m_Header.DbxEntries = m_Descriptor.Dbx
                .Select(p_Pair => ResolveReadable(p_Pair.Value) is DbxReadable s_Dbx
                    ? s_Dbx.Entry
                    : throw new InvalidDataException($"The dbx '{p_Pair.Key}' was not mounted from a cas bundle."))
                .ToArray();
            m_Header.TotalSize += m_Header.DbxEntries.Sum(p_Dbx => p_Dbx.Size);

            if (p_Store != null)
                MoveInto(p_Store);

            return DbObjectConverter.ToDbObject(m_Header);
        }
    }
}
