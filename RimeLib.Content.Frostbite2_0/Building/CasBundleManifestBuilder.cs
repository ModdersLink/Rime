using RimeLib.Content.Building;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Frostbite2_0.Frostbite.Bundles;
using RimeLib.Content.Frostbite2_0.Frostbite.Chunks;
using RimeLib.Content.Frostbite2_0.Mounting;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.IO;
using RimeLib.Shader;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace RimeLib.Content.Frostbite2_0.Building
{
    public class CasBundleManifestBuilder
    {
        protected CasBundle m_Header;

        protected BundleDescriptor m_Descriptor;

        // When set, a payload that the player's game already holds is emitted as a bare sha1 ref, which also names its
        // bundle or superbundle when no catalog has it. Everything else ships its frame verbatim as inline data.
        private readonly ICatalogProbe? m_CatalogProbe;

        // When set, it takes what the game does not have, and the bundle has only the hash.
        private readonly IContentStore? m_Store;

        private readonly List<DataSource> m_Sources = new();

        private readonly IReadOnlyDictionary<GUID, DbObject> m_TextureMeta;

        /// <param name="p_StoredFrames">The stored frames read so far: the bundles of a superbundle often carry the same content.</param>
        public CasBundleManifestBuilder(BundleDescriptor p_Descriptor, ICatalogProbe? p_CatalogProbe, IContentStore? p_Store,
            Dictionary<IReadableObject, (byte[] Data, Sha1 Hash)> p_StoredFrames)
        {
            m_StoredFrameCache = p_StoredFrames;
            m_TextureMeta = TextureChunks.MissingMeta(p_Descriptor);
            m_Descriptor = p_Descriptor;
            m_CatalogProbe = p_CatalogProbe;
            m_Store = p_Store;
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
        // the source is uncompressed. Its sha1 is the same identity a catalog keys entries by.
        private readonly Dictionary<IReadableObject, (byte[] Data, Sha1 Hash)> m_StoredFrameCache;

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

        private (byte[] Data, Sha1 Hash) GetStoredFrame(IReadableObject p_Object) => GetCached(m_StoredFrameCache, p_Object, ReadStoredFrame);

        /// <summary>Replaces the inline data that the game has too by a reference to it.</summary>
        private void ReferToGame()
        {
            if (m_CatalogProbe == null)
                return;

            Refer(m_Header.EbxEntries
                .Concat<CasBundle.IEntry>(m_Header.ResourceEntries)
                .Concat(m_Header.ChunkEntries ?? [])
                .Where(p_Entry => p_Entry.InlineData != null));
            SplitResources();
        }

        private void Refer(IEnumerable<CasBundle.IEntry> p_Entries)
        {
            var s_Entries = p_Entries.ToLookup(p_Entry => m_CatalogProbe!.CatalogContainsEntry(p_Entry.Hash));
            foreach (var s_Entry in s_Entries[true])
                s_Entry.InlineData = null;

            var s_Sources = m_CatalogProbe!.FindSources(s_Entries[false].Select(p_Entry => p_Entry.Hash));
            foreach (var s_Entry in s_Entries[false])
            {
                if (!s_Sources.TryGetValue(s_Entry.Hash, out var s_Source) && !TryFindInToc(s_Entry, out s_Source))
                    continue;

                s_Entry.InlineData = null;
                s_Entry.From = SourceIndex(s_Source);
            }
        }

        /// <summary>
        /// A shader database of a mod has shaders of the game under new names or from several databases. Only the parts that
        /// no database of the game has stay in the mod.
        /// </summary>
        private void SplitResources()
        {
            var s_Resources = m_Header.ResourceEntries.Zip(m_Descriptor.Resources.Values)
                .Where(p_Resource => p_Resource.First.InlineData != null && p_Resource.Second.GetResourceType() == ResourceType.IShaderDatabase)
                .Select(p_Resource => (Entry: p_Resource.First, Data: p_Resource.Second.ReadAll()))
                .ToList();
            if (s_Resources.Count == 0)
                return;

            var s_Game = m_CatalogProbe!.FindResources(ResourceType.IShaderDatabase);
            var (s_Bases, s_Stored) = SplitKept(s_Resources.Select(p_Resource => p_Resource.Data).ToList(), s_Game);
            foreach (var ((s_Entry, s_Data), s_Pieces) in s_Resources.Zip(s_Stored))
            {
                if (s_Pieces == null)
                    continue;

                m_Header.TotalSize += s_Data.Length - s_Entry.Size;
                s_Entry.Pieces = CompressBlocks(s_Pieces);
                s_Entry.InlineData = null;
                s_Entry.Hash = Sha1.FromData(s_Data);
                s_Entry.Size = s_Data.Length;
            }

            if (s_Bases.Length == 0)
                return;

            m_Header.Bases = s_Bases.Select(p_Base => s_Game[p_Base]).Select(p_Base => new CasBundle.Resource
            {
                Name = p_Base.Name, Hash = p_Base.Hash, Size = p_Base.Size, OriginalSize = p_Base.OriginalSize,
                ResourceType = (int)ResourceType.IShaderDatabase
            }).ToArray();
            Refer(m_Header.Bases);
        }

        // The search for a new level goes through more than a gigabyte, and most changes to a level leave its shaders as they
        // were.
        private static readonly KeptResults s_Kept = new("pieces", typeof(CasBundleManifestBuilder));

        private static (int[] Bases, byte[]?[] Stored) SplitKept(IReadOnlyList<byte[]> p_Data, IReadOnlyList<GameResource> p_Game)
        {
            var s_Inputs = KeptResults.Inputs(p_Writer =>
            {
                p_Writer.Write(p_Data.Count);
                foreach (var s_Hash in p_Data.Select(Sha1.FromData).Concat(p_Game.Select(p_Resource => p_Resource.Hash)))
                    p_Writer.Write(s_Hash.ToString());
            });
            using var s_Reader = new BinaryReader(new MemoryStream(s_Kept.Get(s_Inputs, () => KeptResults.Inputs(p_Writer =>
            {
                var (s_Bases, s_Stored) = DataPieces.Split(p_Data, p_Game.Count, p_Index => p_Game[p_Index].Data.ReadAll());
                p_Writer.Write(s_Bases.Length);
                foreach (var s_Base in s_Bases)
                    p_Writer.Write(s_Base);
                foreach (var s_Pieces in s_Stored)
                {
                    p_Writer.Write(s_Pieces?.Length ?? -1);
                    p_Writer.Write(s_Pieces ?? []);
                }
            }))));

            var s_Bases = Enumerable.Range(0, s_Reader.ReadInt32()).Select(_ => s_Reader.ReadInt32()).ToArray();
            return (s_Bases, p_Data.Select(_ => s_Reader.ReadInt32() is >= 0 and var s_Size ? s_Reader.ReadBytes(s_Size) : null).ToArray());
        }

        private bool TryFindInToc(CasBundle.IEntry p_Entry, out DataSource p_Source)
        {
            p_Source = default;
            if (p_Entry is not CasBundle.Chunk s_Entry
                || m_CatalogProbe!.FindTocChunk(s_Entry.Id) is not var (s_Source, s_Chunk)
                || !ReadStoredFrame(s_Chunk).AsSpan().SequenceEqual(s_Entry.InlineData))
                return false;

            p_Source = s_Source;
            return true;
        }

        private void MoveToStore()
        {
            if (m_Store == null)
                return;

            foreach (var s_Entry in m_Header.ResourceEntries.Concat<CasBundle.IEntry>(m_Header.ChunkEntries ?? []).Where(p_Entry => p_Entry.InlineData != null))
            {
                m_Store.Add(new MemoryStream(s_Entry.InlineData!), false);
                s_Entry.InlineData = null;
            }

            foreach (var s_Entry in m_Header.EbxEntries.Where(p_Entry => p_Entry.InlineData != null))
            {
                var s_Stored = m_Store.Add(new MemoryStream(s_Entry.InlineData!), true);
                m_Header.TotalSize += s_Stored.Size - s_Entry.Size;
                s_Entry.Hash = s_Stored.Hash;
                s_Entry.Size = s_Stored.Size;
                s_Entry.Packed = true;
                s_Entry.InlineData = null;
            }
        }

        private int SourceIndex(DataSource p_Source)
        {
            var s_Index = m_Sources.IndexOf(p_Source);
            if (s_Index >= 0)
                return s_Index;

            m_Sources.Add(p_Source);
            return m_Sources.Count - 1;
        }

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
        private static byte[] CompressBlocks(byte[] p_Raw) => SegmentCompressor.CompressAll(new MemoryStream(p_Raw));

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
            if (IsFileBacked(p_Object)) return GetFileBackedCompressed(p_Object).Data;
            return null;
        }

        // The bytes that a bundle stores, or none when it only names the hash.
        private (byte[]? Inline, Sha1 Hash, long Size) GetStored(IReadableObject p_Object, bool p_IsRaw)
        {
            if (p_Object is StoredChunk { Data: var s_Data })
                return (null, s_Data.Hash, s_Data.Size);

            if (!IsNoncasMounted(p_Object) && !(p_IsRaw && IsFileBacked(p_Object)))
                return (GetInlineData(p_Object), GetCompressedHash(p_Object), GetCompressedSize(p_Object));

            var (s_Bytes, s_Hash) = IsNoncasMounted(p_Object) ? GetStoredFrame(p_Object) : GetFileBackedRaw(p_Object);
            return (s_Bytes, s_Hash, s_Bytes.Length);
        }

        // Helper to resolve the underlying IReadableObject from an IReadableObject that may be
        // wrapped inside an ObjectVariant, or may itself be a file/memory-backed reader.
        IReadableObject ResolveReadable(IReadableObject p_Object)
        {
            if (p_Object is ObjectVariant s_Variant) return s_Variant.GetReadable();
            return p_Object; // FileReader, ChunkFileReader, ResourceFileReader, MemoryObject, etc.
        }

        public DbObject GetDbObject()
        {
            for (var s_ResourceIndex = 0; s_ResourceIndex < m_Descriptor.Resources.Count; s_ResourceIndex++)
            {
                var s_ResourcePair = m_Descriptor.Resources.ElementAt(s_ResourceIndex);

                var s_ResourceName = s_ResourcePair.Key;
                var s_ResourceObject = s_ResourcePair.Value;

                // Resolve the underlying readable - supports both mounted ObjectVariant/ResourceVariant
                // and file/memory-backed objects (ResourceFileReader, MemoryResource, etc.)
                var s_Readable = ResolveReadable(s_ResourceObject);

                // Get the metadata (if it exists)
                var s_ResourceMetadata = new byte[16];
                if (s_ResourceObject.TryGetMeta(out var s_MetaData))
                {
                    // This file has meta
                    s_ResourceMetadata = s_MetaData;
                }

                var (s_ResourceInline, s_ResourceHash, s_CompressedSize) = GetStored(s_Readable, false);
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

                // A chunk signals compression only through the flag bit in its guid, with no
                // size and originalSize pair like a resource has, so a compressed frame under an
                // unflagged guid is consumed as raw bytes and the payload comes out corrupt. The
                // noncas builder likewise compresses a chunk only when its guid is flagged.
                var (s_ChunkInline, s_ChunkHash, s_ReadableSize) = GetStored(s_Readable, !s_ChunkId.HasCompressionFlag());

                // The engine counts the range from the start of the stored chunk, inline or not. A non-cas
                // bundle holds only the range.
                if (IsNoncasMounted(s_Readable) && s_RangeStart >= s_ReadableSize)
                    throw new InvalidDataException($"The chunk {s_ChunkId} of bundle {m_Descriptor.BundleName} is only the end of one. A cas bundle needs the whole chunk.");

                // The range counts stored bytes. A file or a memory chunk only knows its size before compression.
                if (IsFileBacked(s_Readable) && s_Readable is not StoredChunk)
                    s_RangeEnd = (int)s_ReadableSize;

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
                // first mip (all 6684 chunks of BF3's mp_subway).
                var s_ShouldWriteEntry = m_Header.ChunkMeta![s_ChunkIndex].Payload.FirstMip != null;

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

                // New or modified EBX is stored raw with size == originalSize, since the game
                // never zlib-compresses EBX. Unchanged EBX keeps its reference or stored bytes.
                var (s_PartitionInline, s_PartitionHash, s_PartitionSize) = GetStored(s_Readable, true);
                var s_PartitionOriginalSize = IsFileBacked(s_Readable) ? s_PartitionSize : s_Readable.GetSize();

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

            // Dbx entries, the editor's text form of the EBX, listed as the game's bundle lists them. The game never reads
            // their data and most have none, so a mod does not get a copy of it.
            m_Header.DbxEntries = m_Descriptor.Dbx
                .Select(p_Pair => ResolveReadable(p_Pair.Value) is DbxReadable { Entry: var s_Dbx }
                    ? new CasBundle.Dbx
                    {
                        Name = s_Dbx.Name,
                        Hash = s_Dbx.Hash,
                        Size = s_Dbx.Size,
                        OriginalSize = s_Dbx.OriginalSize,
                        InlineData = m_CatalogProbe == null ? s_Dbx.InlineData : null
                    }
                    : throw new InvalidDataException($"The dbx '{p_Pair.Key}' was not mounted from a cas bundle."))
                .ToArray();
            m_Header.TotalSize += m_Header.DbxEntries.Sum(p_Dbx => p_Dbx.Size);

            ReferToGame();
            MoveToStore();
            if (m_Sources.Count > 0)
                m_Header.Sources = m_Sources.Select(p_Source => new CasBundle.Source { Superbundle = p_Source.Superbundle, Bundle = p_Source.Bundle }).ToArray();

            return DbObjectConverter.ToDbObject(m_Header);
        }
    }
}
