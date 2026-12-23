using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.CompilerServices;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite2_0.Building;
using RimeLib.Content.Frostbite2_0.Frostbite.Bundles;
using RimeLib.Content.Frostbite2_0.Frostbite.Sb;
using RimeLib.Content.Frostbite2_0.Mounting;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using Xunit;

namespace RimeLib.Tests.Content
{
    /// <summary>
    /// Refs-only cas builds: game content may only ever be a sha1 ref into the game's catalogs, while
    /// mod-authored content stays inline.
    /// </summary>
    public class CasRefsOnlyTest
    {
        private static byte[] Bytes(int p_Seed, int p_Length = 300) =>
            Enumerable.Range(0, p_Length).Select(p_I => (byte)(p_I * 31 + p_Seed)).ToArray();

        // A partition the game ships inline in its own cas bundle.
        private static ObjectVariant GameInline(byte[] p_Data) =>
            new(new InlineReadable(p_Data, Sha1.FromData(p_Data), false), "win32/levels/x/x", "win32/levels/x/x");

        private static (CasBundle Manifest, GameContentReport Report) Build(GameContentMode p_Mode, HashSet<Sha1> p_Catalog,
            Action<BundleBuilder> p_Fill)
        {
            var s_Builder = BundleBuilder.Create("Win32/Test/Test");
            p_Fill(s_Builder);
            var s_Report = new GameContentReport();
            var s_Object = new CasBundleManifestBuilder(s_Builder.Build(), p_Catalog.Contains, p_Mode, s_Report).GetDbObject();
            return (DbObjectConverter.FromDbObject<CasBundle>(s_Object), s_Report);
        }

        [Fact]
        public void RetailInlineEntryInCatalogBecomesRef()
        {
            var s_Game = Bytes(1);
            var (s_Manifest, s_Report) = Build(GameContentMode.RefsOnly, new HashSet<Sha1> { Sha1.FromData(s_Game) },
                p_B => p_B.WithPartition("game/inline", GameInline(s_Game)));

            var s_Ebx = Assert.Single(s_Manifest.EbxEntries);
            Assert.Null(s_Ebx.InlineData);
            Assert.Equal(Sha1.FromData(s_Game), s_Ebx.Hash);
            Assert.Equal(s_Game.Length, s_Ebx.Size);
            Assert.Equal(1, s_Report.InlineMadeRefs);
            Assert.Empty(s_Report.Rejected);
        }

        [Fact]
        public void EmbedModeKeepsRetailInline()
        {
            var s_Game = Bytes(1);
            var (s_Manifest, _) = Build(GameContentMode.Embed, new HashSet<Sha1> { Sha1.FromData(s_Game) },
                p_B => p_B.WithPartition("game/inline", GameInline(s_Game)));

            Assert.Equal(s_Game, Assert.Single(s_Manifest.EbxEntries).InlineData);
        }

        [Fact]
        public void GameEntryNotInCatalogIsRejectedNeverEmbedded()
        {
            var s_Game = Bytes(2);
            var (s_Manifest, s_Report) = Build(GameContentMode.RefsOnly, new HashSet<Sha1>(),
                p_B => p_B.WithPartition("game/missing", GameInline(s_Game)));

            Assert.Empty(s_Manifest.EbxEntries);
            var s_Rejected = Assert.Single(s_Report.Rejected);
            Assert.Equal("ebx", s_Rejected.Kind);
            Assert.Equal("game/missing", s_Rejected.Name);
            Assert.Equal(s_Game.Length, s_Rejected.Size);
            Assert.Contains("win32/levels/x/x", s_Rejected.Source);
        }

        [Fact]
        public void ModAuthoredContentStaysInline()
        {
            var s_Game = Bytes(3);
            var s_Modified = (byte[])s_Game.Clone();
            s_Modified[^1] ^= 1;

            var (s_Manifest, s_Report) = Build(GameContentMode.RefsOnly, new HashSet<Sha1> { Sha1.FromData(s_Game) }, p_B => p_B
                .WithPartition("mod/modified", new MemoryObject(s_Modified))
                .WithPartition("mod/identical", new MemoryObject(s_Game)));

            var s_ByName = s_Manifest.EbxEntries.ToDictionary(p_E => p_E.Name);
            // A modified copy of a game partition is the mod's own work.
            Assert.Equal(s_Modified, s_ByName["mod/modified"].InlineData);
            // A byte-identical copy is the game's partition: it ships as a ref to the game's own bytes.
            Assert.Null(s_ByName["mod/identical"].InlineData);
            Assert.Equal(Sha1.FromData(s_Game), s_ByName["mod/identical"].Hash);
            Assert.Equal(1, s_Report.ModInline);
            Assert.Equal(1, s_Report.ModIdenticalToGame);
            Assert.Empty(s_Report.Rejected);
        }

        [Fact]
        public void ContentBuiltFromGameDataIsGameContent()
        {
            var s_Converted = new MemoryChunk(Bytes(4), null, null) { GameSource = "converted from Frostbite2013_2 chunk" };
            var s_Id = new GUID(Guid.NewGuid());

            var (s_Manifest, s_Report) = Build(GameContentMode.RefsOnlyDrop, new HashSet<Sha1>(),
                p_B => p_B.WithChunk(s_Id, s_Converted));

            Assert.Null(s_Manifest.ChunkEntries);
            var s_Rejected = Assert.Single(s_Report.Rejected);
            Assert.Equal("chunk", s_Rejected.Kind);
            Assert.Equal("converted from Frostbite2013_2 chunk", s_Rejected.Source);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void SliceOfANoncasChunkKeepsAPositiveRange(bool p_Compressed)
        {
            // An expansion level stores only the small mips of a texture: the last part of the chunk.
            const uint c_RangeStart = 1000;
            var s_Data = Bytes(5);
            var s_Stored = p_Compressed ? CompressedBlock(s_Data) : s_Data;
            var s_Path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            File.WriteAllBytes(s_Path + ".sb", s_Stored);
            try
            {
                var s_Id = new GUID(Guid.NewGuid());
                s_Id.SetCompressionFlag(p_Compressed);
                var s_Superbundle = new SuperbundleEntry("win32/levels/x/x", s_Path,
                    new TableOfContents<SuperbundleLayout>(new SuperbundleLayout()));
                var s_Bundle = (BundleManifest)RuntimeHelpers.GetUninitializedObject(typeof(BundleManifest));
                s_Bundle.ContainedBundle = new BundleInfo();
                var s_Slice = new BundleChunkEntry(Sha1.FromData(s_Stored),
                    new BundleManifest.ChunkEntry(s_Id)
                    {
                        RangeStart = c_RangeStart,
                        RangeEnd = c_RangeStart + (uint)s_Stored.Length,
                        LogicalOffset = 65536
                    }, 0, s_Superbundle, s_Bundle, null);

                var (s_Manifest, _) = Build(GameContentMode.Embed, new HashSet<Sha1>(), p_B => p_B.WithChunk(s_Id,
                    new ChunkVariant(s_Slice, s_Slice.RangeStart, s_Slice.RangeEnd, s_Slice.LogicalOffset, null, "x", "x")));

                // The engine cuts [rangeStart, rangeEnd) out of the stored blob, whose size caps rangeEnd.
                var s_Chunk = Assert.Single(s_Manifest.ChunkEntries!);
                var s_Start = s_Chunk.RangeStart!.Value;
                var s_End = System.Math.Min(s_Chunk.RangeEnd!.Value, s_Chunk.InlineData!.Length);
                Assert.True(s_Start < s_End);
                Assert.Equal(s_Stored, s_Chunk.InlineData[s_Start..s_End]);
                Assert.Equal(65536, s_Chunk.LogicalOffset);
                Assert.Equal(p_Compressed ? 0 : (int)c_RangeStart, s_Start);
                Assert.Equal(s_Chunk.InlineData.Length, s_Chunk.Size);
                Assert.Equal(Sha1.FromData(s_Chunk.InlineData), s_Chunk.Hash);
            }
            finally
            {
                File.Delete(s_Path + ".sb");
            }
        }

        private static byte[] CompressedBlock(byte[] p_Data)
        {
            using var s_Zlib = new MemoryStream();
            using (var s_Stream = new ZLibStream(s_Zlib, CompressionLevel.Optimal, true))
                s_Stream.Write(p_Data);
            var s_Block = new byte[8 + s_Zlib.Length];
            BinaryPrimitives.WriteInt32BigEndian(s_Block, p_Data.Length);
            BinaryPrimitives.WriteInt32BigEndian(s_Block.AsSpan(4), (int)s_Zlib.Length);
            s_Zlib.ToArray().CopyTo(s_Block, 8);
            return s_Block;
        }

        [Fact]
        public void RefsOnlyNeedsACatalog()
        {
            Assert.Throws<InvalidOperationException>(() =>
                new CasBundleManifestBuilder(BundleBuilder.Create("Win32/Test/Test").Build(), null, GameContentMode.RefsOnly));
        }
    }
}
