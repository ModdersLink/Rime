using System;
using System.Collections.Generic;
using System.Linq;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite2_0.Building;
using RimeLib.Content.Frostbite2_0.Frostbite.Bundles;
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

        [Fact]
        public void RefsOnlyNeedsACatalog()
        {
            Assert.Throws<InvalidOperationException>(() =>
                new CasBundleManifestBuilder(BundleBuilder.Create("Win32/Test/Test").Build(), null, GameContentMode.RefsOnly));
        }
    }
}
