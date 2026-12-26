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

        public IReadOnlyList<long> BundleSizes => m_Bundles.Select(p_B => (long)p_B.Size).ToList();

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
            BundleManifestBuilder.CompressChunks(p_Descriptor.Chunks, (p_Chunk, p_Segments) =>
            {
                if (p_Descriptor.PayloadStore == null)
                    SerializeChunk(p_Chunk.Key, p_Chunk.Value, p_Segments, s_SbWriter);
                else
                    StoreChunk(p_Chunk.Key, p_Chunk.Value, p_Segments, p_Descriptor);
            });

            // Toc chunks are bare id and sha1 refs with no payload written; the engine fetches them
            // from the catalog by hash.
            foreach (var s_Pair in p_Descriptor.CasTocChunks)
                m_Chunks.Add(new ChunkInfo { Id = s_Pair.Key, Sha1 = s_Pair.Value });

            if (!p_Descriptor.Cas)
            {
                s_SbWriter.Flush();
                m_Toc.Layout.Tag = p_Descriptor.Tag ?? TagOf(p_OutputSbStream);
            }

            // Assign final chunk and bundle info.
            m_Toc.Layout.Chunks = m_Chunks.ToArray();
            m_Toc.Layout.Bundles = m_Bundles.ToArray();

            // Serialize the toc into the toc stream.
            using var s_TocWriter = new RimeWriter(p_OutputTocStream, Endianness.LittleEndian, false);
            m_Toc.Serialize(s_TocWriter);
        }

        /// <summary>A tag that is the same for the same superbundle, whoever builds it.</summary>
        private static Guid TagOf(Stream p_Superbundle)
        {
            if (!p_Superbundle.CanSeek || !p_Superbundle.CanRead)
                return Guid.NewGuid();

            var s_End = p_Superbundle.Position;
            p_Superbundle.Position = 0;
            var s_Hash = SHA1.HashData(p_Superbundle);
            p_Superbundle.Position = s_End;
            return new Guid(s_Hash.AsSpan(0, 16));
        }

        private void SerializeChunk(GUID p_Id, IChunkObject p_Chunk, IReadOnlyList<SegmentCompressor.Segment>? p_Segments, RimeWriter p_SbWriter)
        {
            var s_Offset = p_SbWriter.Position;
            WriteChunk(p_Chunk, p_Segments, p_SbWriter);

            // Add chunk info to layout.
            m_Chunks.Add(new ChunkInfo { Id = p_Id, Offset = s_Offset, Size = p_SbWriter.Position - s_Offset });
        }

        /// <summary>Adds a chunk as the game's own cas superbundles have theirs: its bytes are in a catalog, and the toc has their sha1.</summary>
        private void StoreChunk(GUID p_Id, IChunkObject p_Chunk, IReadOnlyList<SegmentCompressor.Segment>? p_Segments, SuperbundleDescriptor p_Descriptor)
        {
            using var s_Stream = new MemoryStream();
            using var s_Writer = new RimeWriter(s_Stream, Endianness.BigEndian, false);
            WriteChunk(p_Chunk, p_Segments, s_Writer);
            s_Writer.Flush();

            var s_Data = s_Stream.ToArray();
            var s_Hash = Sha1.FromData(s_Data);
            if (p_Descriptor.CatalogProbe?.Invoke(s_Hash) != true)
                p_Descriptor.PayloadStore!.Add(s_Hash, s_Data);
            m_Chunks.Add(new ChunkInfo { Id = p_Id, Sha1 = s_Hash });
        }

        private static void WriteChunk(IChunkObject p_Chunk, IReadOnlyList<SegmentCompressor.Segment>? p_Segments, RimeWriter p_SbWriter)
        {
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
            // Bundles
            var s_BundlesListObject = new DbObject();
            var s_StoredFrames = new Dictionary<IReadableObject, CasBundleManifestBuilder.StoredFrame>();
            using var s_Manifest = new MemoryStream();
            using var s_ManifestWriter = new RimeWriter(s_Manifest);

            foreach (var s_Pair in p_Descriptor.Bundles)
            {
                var s_Builder = new CasBundleManifestBuilder(s_Pair.Value, p_Descriptor.CatalogProbe, s_StoredFrames);
                var s_Object = s_Builder.GetDbObject(p_Descriptor.PayloadStore);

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
                m_Bundles.Add(new BundleInfo
                {
                    Id = p_Descriptor.TocIds.GetValueOrDefault(s_Pair.Key) ?? s_Pair.Value.BundleName,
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
            var s_Offset = p_SbWriter.Position - 2 - m_Bundles.Sum(p_Bundle => p_Bundle.Size);
            foreach (var s_Bundle in m_Bundles)
            {
                s_Bundle.Offset = s_Offset;
                s_Offset += s_Bundle.Size;
            }
        }

        public EngineType[] GetSupportedEngines()
        {
            return new[] { EngineType.Frostbite2_0 };
        }
    }
}
