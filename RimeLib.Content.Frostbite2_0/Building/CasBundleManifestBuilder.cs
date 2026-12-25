using RimeLib.Content.Building;
using RimeLib.Content.Frostbite2_0.Frostbite.Bundles;
using RimeLib.Content.Frostbite2_0.Frostbite.Chunks;
using RimeLib.Content.Frostbite2_0.Mounting;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.IO;
using RimeLib.IO.Conversion;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ICSharpCode.SharpZipLib.Zip.Compression;
using ICSharpCode.SharpZipLib.Zip.Compression.Streams;

namespace RimeLib.Content.Frostbite2_0.Building
{
    public class CasBundleManifestBuilder
    {
        protected CasBundle m_Header;

        protected BundleDescriptor m_Descriptor;

        // When set, a noncas source whose stored frame the player's catalog already holds is emitted
        // as a bare sha1 ref. Everything else ships its frame verbatim as inline data.
        private readonly Func<Sha1, bool>? m_CatalogProbe;

        // Refs-only modes: every game-sourced entry must become a ref the game's own catalogs resolve.
        private readonly GameContentMode m_GameContent;
        private readonly GameContentReport m_Report;

        private bool RefsOnly => m_GameContent != GameContentMode.Embed;

        public CasBundleManifestBuilder(BundleDescriptor p_Descriptor, Func<Sha1, bool>? p_CatalogProbe = null,
            GameContentMode p_GameContent = GameContentMode.Embed, GameContentReport? p_Report = null)
        {
            m_Descriptor = p_Descriptor;
            m_CatalogProbe = p_CatalogProbe;
            m_GameContent = p_GameContent;
            m_Report = p_Report ?? new GameContentReport();

            if (RefsOnly && p_CatalogProbe == null)
                throw new InvalidOperationException("A refs-only cas build needs the game's catalog probe.");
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
                && p_Object is not SbChunkEntry
                && p_Object is not DbxReadable;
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
        private readonly Dictionary<IReadableObject, (byte[] Data, Sha1 Hash)> m_StoredFrameCache = new();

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

        private (byte[] Data, Sha1 Hash) GetStoredFrame(IReadableObject p_Object)
        {
            return GetCached(m_StoredFrameCache, p_Object, p_Source =>
            {
                using var s_Reader = p_Source.GetReader();

                if (s_Reader is ZlibRimeReader s_SelfZlib)
                    return s_SelfZlib.GetRawBytes();
                if (s_Reader.BaseStream is ZlibRimeReader s_Zlib)
                    return s_Zlib.GetRawBytes();

                var s_Length = (int)(s_Reader.Length - s_Reader.Position);
                return s_Length > 0 ? s_Reader.ReadBytes(s_Length) : Array.Empty<byte>();
            });
        }

        private (byte[] Data, Sha1 Hash) GetFileBackedCompressed(IReadableObject p_Object)
        {
            return GetCached(m_CompressedCache, p_Object, p_Source =>
            {
                using var s_Reader = p_Source.GetReader();
                return CompressBlocks(s_Reader.ReadBytes((int)s_Reader.Length));
            });
        }

        private (byte[] Data, Sha1 Hash) GetFileBackedRaw(IReadableObject p_Object)
        {
            return GetCached(m_RawCache, p_Object, p_Source =>
            {
                using var s_Reader = p_Source.GetReader();
                return s_Reader.ReadBytes((int)s_Reader.Length);
            });
        }

        // Compresses raw bytes into the zlib block payload format: a run of segments, each one a
        // big-endian uint32 original size, a big-endian uint32 compressed size and the deflate data,
        // with each segment covering at most 0x10000 uncompressed bytes. Mirrors the noncas
        // BundleManifestBuilder so ZlibRimeReader and the game read it back.
        private static byte[] CompressBlocks(byte[] p_Raw)
        {
            using var s_Output = new MemoryStream();

            var s_Offset = 0;
            do
            {
                var s_BlockSize = System.Math.Min(0x10000, p_Raw.Length - s_Offset);

                using var s_DeflateOutput = new MemoryStream();
                using (var s_Deflate = new DeflaterOutputStream(s_DeflateOutput, new Deflater(Deflater.BEST_COMPRESSION), 4096))
                {
                    s_Deflate.Write(p_Raw, s_Offset, s_BlockSize);
                    s_Deflate.Finish();
                }

                var s_Block = s_DeflateOutput.ToArray();

                // A full block that deflating did not shrink is written verbatim, as the game's own
                // builder does. That is also the only shape read back as stored, so a deflated full
                // block of exactly that length would be misread.
                var s_Stored = s_BlockSize == ZlibRimeReader.c_MaxSegmentSize && s_Block.Length >= s_BlockSize;

                s_Output.Write(EndianBitConverter.Big.GetBytes((uint)s_BlockSize));
                s_Output.Write(EndianBitConverter.Big.GetBytes((uint)(s_Stored ? s_BlockSize : s_Block.Length)));

                if (s_Stored)
                    s_Output.Write(p_Raw, s_Offset, s_BlockSize);
                else
                    s_Output.Write(s_Block);

                s_Offset += s_BlockSize;
            }
            while (s_Offset < p_Raw.Length);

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
                return GetFileBackedCompressed(p_Object).Data;
            return null;
        }

        // Helper to resolve the underlying IReadableObject from an IReadableObject that may be
        // wrapped inside an ObjectVariant, or may itself be a file/memory-backed reader.
        internal static IReadableObject ResolveReadable(IReadableObject p_Object)
        {
            if (p_Object is ObjectVariant s_Variant) return s_Variant.GetReadable();
            return p_Object; // FileReader, ChunkFileReader, ResourceFileReader, MemoryReader, etc.
        }

        /// <summary>
        /// Where a game-sourced entry came from, or null when the mod authored it. Mounted readables are
        /// the game's; file- and memory-backed ones (new or modified partitions, generated resources,
        /// files) are the mod's, unless they declare game bytes they were built from (IGameDerived).
        /// </summary>
        internal static string? GameSourceOf(IReadableObject p_Original, IReadableObject p_Readable)
        {
            if (p_Readable is IGameDerived { GameSource: { } s_Derived })
                return s_Derived;
            if (p_Original is IGameDerived { GameSource: { } s_DerivedOriginal })
                return s_DerivedOriginal;
            if (IsFileBacked(p_Readable))
                return null;
            if (p_Original is IObjectVariant s_Variant)
                return $"{s_Variant.GetContainedSuperbundle()} / {s_Variant.GetContainedBundle() ?? "(toc)"}";
            return p_Readable.GetType().Name;
        }

        /// <summary>
        /// Refs-only gate for one entry, called with the hash, size and inline data the entry would
        /// otherwise be written with. Mod-authored entries pass unchanged. A game entry becomes a bare ref
        /// when its hash is in the game's catalogs; otherwise it is recorded as rejected and false is
        /// returned, and the caller leaves it out (the serializer then fails a strict build).
        /// </summary>
        private bool Enforce(string p_Kind, string p_Name, IReadableObject p_Original, IReadableObject p_Readable,
            Sha1? p_Hash, long p_Size, ref byte[]? p_Inline, string? p_CannotRef = null)
        {
            if (!RefsOnly)
                return true;

            var s_Source = GameSourceOf(p_Original, p_Readable);
            if (s_Source == null)
            {
                if (p_Inline != null)
                {
                    m_Report.ModInline++;
                    m_Report.ModInlineBytes += p_Inline.Length;
                }
                return true;
            }

            string? s_Reason;
            if (p_Readable is IGameDerived { GameSource: not null } || p_Original is IGameDerived { GameSource: not null })
                s_Reason = "built from game data; no catalog holds these bytes";
            else if (p_CannotRef != null)
                s_Reason = p_CannotRef;
            else if (p_Hash == null || !m_CatalogProbe!(p_Hash))
                s_Reason = "sha1 not in the game's cas.cat";
            else
                s_Reason = null;

            if (s_Reason == null)
            {
                if (p_Inline != null)
                    m_Report.InlineMadeRefs++;
                m_Report.GameRefs++;
                p_Inline = null;
                return true;
            }

            m_Report.Rejected.Add(new GameContentEntry(m_Descriptor.BundleName, p_Kind, p_Name, p_Size, s_Source, s_Reason));
            return false;
        }

        public DbObject GetDbObject()
        {
            var s_ResourceEntries = new List<CasBundle.Resource>();
            var s_ChunkEntries = new List<CasBundle.Chunk>();
            var s_ChunkMetas = new List<ChunkEntry.ChunkMetaEntry>();
            var s_EbxEntries = new List<CasBundle.Ebx>();

            for (var s_ResourceIndex = 0; s_ResourceIndex < m_Descriptor.Resources.Count; s_ResourceIndex++)
            {
                var s_ResourcePair = m_Descriptor.Resources.ElementAt(s_ResourceIndex);

                var s_ResourceName = s_ResourcePair.Key;
                var s_ResourceObject = s_ResourcePair.Value;

                // Resolve the underlying readable - supports both mounted ObjectVariant/ResourceVariant
                // and file/memory-backed objects (ResourceFileReader, ResourceMemoryReader, etc.)
                var s_Readable = ResolveReadable(s_ResourceObject);

                // Get the metadata (if it exists)
                var s_ResourceMetadata = new byte[0];
                if (s_ResourceObject.TryGetMeta(out var s_MetaData))
                {
                    // This file has meta
                    s_ResourceMetadata = s_MetaData;
                }

                long s_CompressedSize;
                Sha1? s_ResourceHash;
                byte[]? s_ResourceInline;

                if (IsNoncasMounted(s_Readable))
                {
                    // A catalog hit becomes a bare ref, a miss ships the frame verbatim.
                    var (s_Stored, s_StoredHash) = GetStoredFrame(s_Readable);
                    s_CompressedSize = s_Stored.Length;
                    s_ResourceHash = s_StoredHash;
                    s_ResourceInline = m_CatalogProbe != null && m_CatalogProbe(s_StoredHash) ? null : s_Stored;
                }
                else
                {
                    s_CompressedSize = GetCompressedSize(s_Readable);
                    s_ResourceHash = GetCompressedHash(s_Readable);
                    s_ResourceInline = GetInlineData(s_Readable);
                }

                if (!Enforce("res", s_ResourceName, s_ResourceObject, s_Readable, s_ResourceHash, s_CompressedSize, ref s_ResourceInline))
                    continue;
                m_Report.Count(m_Descriptor.BundleName, "res", s_CompressedSize, s_ResourceInline != null);

                s_ResourceEntries.Add(new CasBundle.Resource
                {
                    Name = s_ResourceName,
                    ResourceType = (int)s_ResourceObject.GetResourceType(),
                    Hash = s_ResourceHash!,
                    Meta = s_ResourceMetadata,
                    Size = s_CompressedSize,
                    OriginalSize = s_Readable.GetSize(),
                    InlineData = s_ResourceInline
                });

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
                Sha1? s_ChunkHash;
                byte[]? s_ChunkInline;
                string? s_CannotRef = null;

                if (IsNoncasMounted(s_Readable))
                {
                    var (s_Stored, s_StoredHash) = GetStoredFrame(s_Readable);
                    s_ReadableSize = s_Stored.Length;
                    s_ChunkHash = s_StoredHash;
                    // A sliced source only keeps its slice semantics as inline data, since a ref would
                    // re-base the range against a slice-sized blob. Only whole chunks become refs.
                    var s_Sliced = s_RangeStart != 0 || s_LogicalOffset != 0;
                    var s_CanRef = !s_Sliced && m_CatalogProbe != null && m_CatalogProbe(s_StoredHash);
                    s_ChunkInline = s_CanRef ? null : s_Stored;
                    if (s_Sliced)
                    {
                        s_CannotRef = "slice of a noncas chunk; a ref would address the whole blob";
                        // The engine takes the range as offsets into the stored blob, which holds only the
                        // slice. With the game's rangeStart the entry got a negative length, and the loader
                        // waited for its data forever. A compressed chunk is placed by its logicalOffset, so
                        // its range is the whole blob. An uncompressed one is placed by rangeStart itself,
                        // so the blob keeps its place in the chunk.
                        if (!s_ChunkId.HasCompressionFlag())
                        {
                            s_ChunkInline = new byte[s_RangeStart + s_Stored.Length];
                            s_Stored.CopyTo(s_ChunkInline, s_RangeStart);
                            s_ChunkHash = Sha1.FromData(s_ChunkInline);
                            s_ReadableSize = s_ChunkInline.Length;
                        }
                        else
                        {
                            s_RangeStart = 0;
                        }

                        s_RangeEnd = (int)s_ReadableSize;
                    }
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
                    s_ChunkInline = s_Raw;
                }
                else
                {
                    s_ReadableSize = GetCompressedSize(s_Readable);
                    s_ChunkHash = GetCompressedHash(s_Readable);
                    s_ChunkInline = GetInlineData(s_Readable);
                }

                if (!Enforce("chunk", s_ChunkId.ToString(), s_ChunkObject, s_Readable, s_ChunkHash, s_ReadableSize, ref s_ChunkInline, s_CannotRef))
                    continue;
                m_Report.Count(m_Descriptor.BundleName, "chunk", s_ReadableSize, s_ChunkInline != null);

                ChunkEntry.ChunkMetaEntry s_ChunkMeta;

                // The record carried for the chunk's owner wins, then the chunk's own.
                if (m_Descriptor.ChunkMeta.TryGetValue(s_ChunkId, out var s_OwnedMeta))
                {
                    s_ChunkMeta = DbObjectConverter.FromDbObject<ChunkEntry.ChunkMetaEntry>(s_OwnedMeta);
                }
                else if (s_ChunkObject.TryGetMeta(out DbObject? s_MetaData))
                {
                    s_ChunkMeta = DbObjectConverter.FromDbObject<ChunkEntry.ChunkMetaEntry>(s_MetaData);
                }
                else
                {
                    // With no stored meta, fall back to the chunk's asset name hash the way the noncas
                    // builder does. A texture chunk left with h32=0 loses its association with the
                    // texture and never renders; other chunk kinds tolerate it.
                    var s_Entry = new ChunkEntry.ChunkMetaEntry();
                    var s_NameHash = s_ChunkObject.GetAssetNameHash();
                    if (s_NameHash.HasValue)
                        s_Entry.AssetNameHash = s_NameHash.Value;
                    s_ChunkMeta = s_Entry;
                }

                // The game lists a chunk's range exactly when it is a texture's, i.e. its meta names a
                // first mip (all 6684 chunks of BF3's mp_subway). A slice always needs its range: in a clone of
                // a noncas bundle the record beside a chunk is not the chunk's own.
                var s_ShouldWriteEntry = s_ChunkMeta.Payload.FirstMip != null || s_RangeStart != 0 || s_LogicalOffset != 0;

                s_ChunkMetas.Add(s_ChunkMeta);
                s_ChunkEntries.Add(new CasBundle.Chunk
                {
                    Id = s_ChunkId,
                    Hash = s_ChunkHash!,
                    Size = s_ReadableSize,
                    RangeStart = s_ShouldWriteEntry ? s_RangeStart : null,
                    RangeEnd = s_ShouldWriteEntry ? s_RangeEnd : null,
                    LogicalOffset = s_ShouldWriteEntry ? s_LogicalOffset : null,
                    InlineData = s_ChunkInline
                });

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
                Sha1? s_PartitionHash;
                byte[]? s_PartitionInline;

                if (IsFileBacked(s_Readable))
                {
                    // New or modified EBX is stored raw with size == originalSize, since the game
                    // never zlib-compresses EBX.
                    var (s_Raw, s_RawHash) = GetFileBackedRaw(s_Readable);
                    s_PartitionInline = s_Raw;
                    s_PartitionSize = s_Raw.Length;
                    s_PartitionOriginalSize = s_Raw.Length;
                    s_PartitionHash = s_RawHash;

                    // EBX is stored raw, so a mod partition byte-identical to a game one (an unmodified
                    // add_raw_partition, say) has the game's own catalog key: ref it rather than ship it.
                    if (RefsOnly && GameSourceOf(s_PartitionObject, s_Readable) == null && m_CatalogProbe!(s_RawHash))
                    {
                        s_PartitionInline = null;
                        m_Report.ModIdenticalToGame++;
                    }
                }
                else if (IsNoncasMounted(s_Readable))
                {
                    // Since EBX is stored raw, the stored frame of an embedded noncas partition is
                    // the raw partition itself.
                    var (s_Stored, s_StoredHash) = GetStoredFrame(s_Readable);
                    s_PartitionSize = s_Stored.Length;
                    s_PartitionOriginalSize = s_Readable.GetSize();
                    s_PartitionHash = s_StoredHash;
                    s_PartitionInline = m_CatalogProbe != null && m_CatalogProbe(s_StoredHash) ? null : s_Stored;
                }
                else
                {
                    // Unchanged EBX keeps its existing catalog reference or inline data.
                    s_PartitionSize = GetCompressedSize(s_Readable);
                    s_PartitionOriginalSize = s_Readable.GetSize();
                    s_PartitionHash = GetCompressedHash(s_Readable);
                    s_PartitionInline = GetInlineData(s_Readable);
                }

                if (!Enforce("ebx", s_PartitionName, s_PartitionObject, s_Readable, s_PartitionHash, s_PartitionSize, ref s_PartitionInline))
                    continue;
                m_Report.Count(m_Descriptor.BundleName, "ebx", s_PartitionSize, s_PartitionInline != null);

                s_EbxEntries.Add(new CasBundle.Ebx
                {
                    Name = s_PartitionName,
                    Size = s_PartitionSize,
                    OriginalSize = s_PartitionOriginalSize,
                    Hash = s_PartitionHash!,
                    InlineData = s_PartitionInline
                });

                // Update totalSize
                m_Header.TotalSize += s_PartitionSize;
            }

            // Dbx entries, the editor's text form of the EBX, listed as the game's bundle lists them.
            var s_DbxEntries = new List<CasBundle.Dbx>();
            foreach (var (s_DbxName, s_DbxObject) in m_Descriptor.Dbx)
            {
                if (ResolveReadable(s_DbxObject) is not DbxReadable s_Dbx)
                    throw new InvalidDataException($"The dbx '{s_DbxName}' was not mounted from a cas bundle.");

                // Dbx is the editor's text form and the engine never fetches it: of retail BF3's 386,895 cas
                // dbx entries, 385,975 are bare refs whose sha1 no catalog holds, and the other 920 (all under
                // 256 bytes) are inline and in no catalog either. Refs-only therefore writes an inline dbx
                // the way retail writes every other one, as a bare ref, instead of shipping its bytes.
                var s_Entry = s_Dbx.Entry;
                if (RefsOnly && s_Entry.InlineData != null)
                {
                    s_Entry = new CasBundle.Dbx { Name = s_Entry.Name, Hash = s_Entry.Hash, Size = s_Entry.Size, OriginalSize = s_Entry.OriginalSize };
                    m_Report.DbxInlineMadeRefs++;
                }

                s_DbxEntries.Add(s_Entry);
            }
            m_Header.DbxEntries = s_DbxEntries.ToArray();
            m_Header.TotalSize += m_Header.DbxEntries.Sum(p_Dbx => p_Dbx.Size);

            m_Header.ResourceEntries = s_ResourceEntries.ToArray();
            m_Header.EbxEntries = s_EbxEntries.ToArray();
            // A retail manifest without chunks has neither list (mp_subway's patch superbundle: the 5
            // bundles without chunks), which also holds when every chunk was dropped.
            m_Header.ChunkEntries = s_ChunkEntries.Count == 0 ? null : s_ChunkEntries.ToArray();
            m_Header.ChunkMeta = s_ChunkMetas.Count == 0 ? null : s_ChunkMetas.ToArray();

            return DbObjectConverter.ToDbObject(m_Header);
        }
    }
}
