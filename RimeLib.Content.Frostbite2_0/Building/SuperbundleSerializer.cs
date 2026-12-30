using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite2_0.Frostbite.Sb;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.IO;
using RimeLib.IO.Conversion;

namespace RimeLib.Content.Frostbite2_0.Building
{
    public class SuperbundleSerializer : ISuperbundleSerializer
    {
        private TableOfContents<SuperbundleLayout> m_Toc = new TableOfContents<SuperbundleLayout>(new SuperbundleLayout());

        private List<ChunkInfo> m_Chunks = new List<ChunkInfo>();
        private List<BundleInfo> m_Bundles = new List<BundleInfo>();
        private List<string> m_Warnings = new List<string>();

        public IReadOnlyList<string> Warnings => m_Warnings;

        public void Serialize(SuperbundleDescriptor p_Descriptor, Stream p_OutputSbStream, Stream p_OutputTocStream)
        {
            // Re-initialize everything.
            m_Toc = new TableOfContents<SuperbundleLayout>(new SuperbundleLayout());
            m_Chunks = new List<ChunkInfo>();
            m_Bundles = new List<BundleInfo>();
            m_Warnings = new List<string>();

            // Set up an sb writer to use.
            using var s_SbWriter = new RimeWriter(p_OutputSbStream, Endianness.BigEndian, false);

            // Set basic layout properties.
            m_Toc.Layout.Name = p_Descriptor.SuperbundleName;
            m_Toc.Layout.AlwaysEmitSuperbundle = !p_Descriptor.Cas;
            if (p_Descriptor.Cas)
                m_Toc.Layout.Cas = p_Descriptor.Cas;
            else
                m_Toc.Layout.Tag = p_Descriptor.Tag ?? Guid.NewGuid();

            if (p_Descriptor.Cas)
            {
                SerializeCasBundles(p_Descriptor, s_SbWriter);
            }
            else
            {
                // Serialize non-cas bundles.
                foreach (var s_Pair in p_Descriptor.Bundles)
                {
                    SerializeBundle(p_Descriptor.TocIds.GetValueOrDefault(s_Pair.Key) ?? s_Pair.Key, s_Pair.Value, s_SbWriter);
                }
            }

            // TODO: Validate that this code produces in the toc not sb for cas bundles?
            // Serialize chunks.
            var s_Chunks = p_Descriptor.Chunks.ToLookup(p_Chunk =>
                GetHash(p_Chunk.Value) is { } s_Hash && p_Descriptor.CatalogProbe?.CatalogContainsEntry(s_Hash) == true);
            if (p_Descriptor.Store is { } s_Store)
            {
                foreach (var (s_Id, s_Chunk) in s_Chunks[false])
                    m_Chunks.Add(new ChunkInfo { Id = s_Id, Sha1 = StoreChunk(s_Store, s_Id, s_Chunk) });
            }
            else
            {
                BundleManifestBuilder.CompressChunks(s_Chunks[false],
                    (p_Chunk, p_Segments) => SerializeChunk(p_Chunk.Key, p_Chunk.Value, p_Segments, s_SbWriter));
            }

            // Toc chunks are bare id and sha1 refs with no payload written; the engine fetches them
            // from the catalog by hash.
            foreach (var (s_Id, s_Chunk) in s_Chunks[true])
                m_Chunks.Add(new ChunkInfo { Id = s_Id, Sha1 = GetHash(s_Chunk) });

            foreach (var s_Pair in p_Descriptor.CasTocChunks)
                m_Chunks.Add(new ChunkInfo { Id = s_Pair.Key, Sha1 = s_Pair.Value });

            // Assign final chunk and bundle info.
            m_Toc.Layout.Chunks = m_Chunks.ToArray();
            m_Toc.Layout.Bundles = m_Bundles.ToArray();

            // Serialize the toc into the toc stream.
            using var s_TocWriter = new RimeWriter(p_OutputTocStream, Endianness.LittleEndian, false);
            m_Toc.Serialize(s_TocWriter);
        }

        private static Sha1? GetHash(IChunkObject p_Chunk) => (p_Chunk as IObjectWithHash)?.GetCompressedHash();

        private static Sha1 StoreChunk(IContentStore p_Store, GUID p_Id, IChunkObject p_Chunk)
        {
            if (p_Chunk is StoredChunk s_Stored)
                return s_Stored.Data.Hash;

            using var s_Reader = p_Chunk.GetReader();
            return s_Reader.BaseStream is ZlibRimeReader s_Compressed
                ? p_Store.Add(new MemoryStream(s_Compressed.GetRawBytes()), false).Hash
                : p_Store.Add(s_Reader, p_Id.HasCompressionFlag()).Hash;
        }

        private void SerializeChunk(GUID p_Id, IChunkObject p_Chunk, IReadOnlyList<SegmentCompressor.Segment>? p_Segments, RimeWriter p_SbWriter)
        {
            var s_Offset = p_SbWriter.Position;

            if (p_Segments != null)
            {
                BundleManifestBuilder.WriteCompressed(p_SbWriter, p_Segments);
            }
            else
            {
                using var s_ChunkReader = p_Chunk.GetReader();
                if (s_ChunkReader.BaseStream is ZlibRimeReader s_Compressed)
                    p_SbWriter.Write(s_Compressed.GetRawBytes());
                else
                    s_ChunkReader.CopyTo(p_SbWriter);
            }

            // Add chunk info to layout.
            m_Chunks.Add(new ChunkInfo { Id = p_Id, Offset = s_Offset, Size = p_SbWriter.Position - s_Offset });
        }

        private void SerializeBundle(string p_Path, BundleDescriptor p_Descriptor, RimeWriter p_SbWriter)
        {
            var s_BundleInfo = new BundleInfo
            {
                Id = p_Path,
                Offset = p_SbWriter.Position,
                Size = 0,
                Checksum = new Sha1(),
            };

            var s_Builder = new BundleManifestBuilder(p_Descriptor);
            s_Builder.Serialize(p_SbWriter);
            m_Warnings.AddRange(s_Builder.Warnings);

            // Calculate size.
            s_BundleInfo.Size = p_SbWriter.Position - s_BundleInfo.Offset;
            s_BundleInfo.Checksum = s_Builder.Checksum;

            // Add bundle to layout.
            m_Bundles.Add(s_BundleInfo);
        }

        private void SerializeCasBundles(SuperbundleDescriptor p_Descriptor, RimeWriter p_SbWriter)
        {
            var s_StoredFrames = new Dictionary<IReadableObject, (byte[] Data, Sha1 Hash)>();
            var s_Bundles = p_Descriptor.Bundles.Select(p_Pair =>
            {
                var s_Builder = new CasBundleManifestBuilder(p_Pair.Value, p_Descriptor.CatalogProbe, p_Descriptor.Store, s_StoredFrames);
                return (p_Descriptor.TocIds.GetValueOrDefault(p_Pair.Key) ?? p_Pair.Value.BundleName, s_Builder.GetDbObject());
            });

            m_Bundles.AddRange(WriteCasBundles(s_Bundles, p_SbWriter));
        }

        /// <summary>Writes the .sb of a cas superbundle and returns the bundle list for its toc.</summary>
        public static List<BundleInfo> WriteCasBundles(IEnumerable<(string Id, DbObject Bundle)> p_Bundles, RimeWriter p_SbWriter)
        {
            var s_Bundles = new List<BundleInfo>();
            var s_BundlesListObject = new DbObject();
            using var s_Manifest = new MemoryStream();
            using var s_ManifestWriter = new RimeWriter(s_Manifest);

            foreach (var (s_Id, s_Object) in p_Bundles)
            {
                // Has the Object | Anon
                var s_AnonDbObjectElement = new DbObjectElement(s_Object, false);

                s_BundlesListObject.AddElement(s_AnonDbObjectElement);

                // Serialize the same element on its own to get the exact bytes it will contribute to
                // the bundles list.
                var s_FullObject = new DbObject();
                s_FullObject.AddElement(s_AnonDbObjectElement);
                s_Manifest.SetLength(0);
                s_FullObject.Serialize(s_ManifestWriter);
                s_ManifestWriter.Flush();
                s_Manifest.Position = 0;

                // Keep the caller's casing. Two WORKING cas mod superbundles on this machine --
                // watershaderportfft and terrain_tools_baked -- list their bundles as
                // "Win32/watershaderportfft/mp_017b" and "Win32/watertools/mp_007b", i.e. original
                // case, while the noncas path lowercases. Lowercasing here to match noncas is a
                // regression against the only known-good reference.
                s_Bundles.Add(new BundleInfo
                {
                    Id = s_Id,
                    Size = s_Manifest.Length,
                    Checksum = new Sha1(SHA1.HashData(s_Manifest))
                });
            }

            s_BundlesListObject.AddElement(new DbObjectElement());


            var s_CasBundleListObject = new DbObject();
            s_CasBundleListObject.AddElement(new DbObjectElement("bundles", s_BundlesListObject, true));
            s_CasBundleListObject.AddElement(new DbObjectElement());

            var s_Anon = new DbObjectElement(s_CasBundleListObject, false);

            // Create the parent object
            var s_CasDbObject = new DbObject();
            s_CasDbObject.AddElement(s_Anon);

            // Straight into the file: the payloads of a level's bundles are too large for a copy in memory.
            using var s_Writer = new RimeWriter(p_SbWriter.BaseStream, Endianness.LittleEndian, false);
            s_CasDbObject.Serialize(s_Writer);
            s_Writer.Flush();

            // The toc references each bundle manifest by its offset. The manifests end where the list and the object around
            // it do, with a zero byte each. What is before the first one has no fixed size.
            var s_Offset = p_SbWriter.Position - 2 - s_Bundles.Sum(p_Bundle => p_Bundle.Size);
            foreach (var s_Bundle in s_Bundles)
            {
                s_Bundle.Offset = s_Offset;
                s_Offset += s_Bundle.Size;
            }

            return s_Bundles;
        }

        public EngineType[] GetSupportedEngines()
        {
            return new[] { EngineType.Frostbite2_0 };
        }
    }
}
