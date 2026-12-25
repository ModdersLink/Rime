using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Frostbite2_0.Building;
using RimeLib.Content.Frostbite2_0.Frostbite.Cas;
using RimeLib.Content.Frostbite2_0.Frostbite.Sb;
using RimeLib.Content.Frostbite2_0.Mounting;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.IO.Conversion;
using RimeLib.Toolkit.Building;
using Xunit;

namespace RimeLib.Tests.Building;

/// <summary>Superbundles split so that a client can download them.</summary>
public sealed class SplitOutputTest : IDisposable
{
    private const string c_Level = "Win32/Levels/Yard/Yard";
    private const string c_Chunks = "Win32/Chunks/Yard";
    private const int c_NameHash = 0x1234567;

    private readonly string m_Folder = Directory.CreateTempSubdirectory("rime_split_").FullName;

    public SplitOutputTest() => System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(EngineMounter).TypeHandle);

    public void Dispose() => Directory.Delete(m_Folder, true);

    [Theory]
    [InlineData(new long[] { 60, 50, 28, 40, 3 }, new[] { "0,2,4", "1,3" })]
    [InlineData(new long[] { 100, 150, 1 }, new[] { "0", "1", "2" })]
    [InlineData(new long[0], new string[0])]
    public void PartsStayBelowTheLimit(long[] p_Sizes, string[] p_Expected)
    {
        var s_Parts = SplitOutput.Parts(p_Sizes.Select((p_S, i) => (i, p_S)), 100);
        Assert.Equal(p_Expected, s_Parts.Select(p_P => string.Join(',', p_P)));
    }

    [Fact]
    public void AFileAboveTheLimitIsRefusedByName()
    {
        SplitOutput.Check([("a.sb", 100)], 100);
        var s_Error = Assert.Throws<BuildException>(() => SplitOutput.Check([("a.sb", 100), ("b.sb", 101)], 100, [("levels/b", 90)]));
        Assert.Equal(BuildError.TooLarge, s_Error.Error.Code);
        Assert.Contains("b.sb", s_Error.Message);
        Assert.Contains("levels/b", s_Error.Message);
        Assert.DoesNotContain("a.sb", s_Error.Message);
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public void EverythingIsStillThereAfterTheSplit(bool p_Cas, bool p_Compressed)
    {
        const long c_Limit = 400_000;
        var s_Builder = SuperbundleBuilder.Create(EngineType.Frostbite2_0, c_Level, p_Cas);
        var s_Textures = new Dictionary<GUID, byte[]>();
        var s_Sounds = new Dictionary<GUID, byte[]>();
        for (var b = 0; b < 3; ++b)
        {
            var s_Bundle = BundleBuilder.Create($"Win32/Levels/Yard/Part{b}");
            s_Bundle.WithPartition($"levels/yard/part{b}", new MemoryObject(Noise(150_000, 100 + b)));
            for (var i = 0; i < 3; ++i)
            {
                // The second texture is in every bundle.
                var s_Seed = i == 1 ? 1 : 10 * b + i;
                var s_Id = Id(s_Seed, p_Compressed);
                s_Textures[s_Id] = Noise(131_072 + 32_768 + 8_192, s_Seed);
                s_Bundle.WithResource($"yard/texture{s_Seed}", new MemoryResource($"yard/texture{s_Seed}", Header(s_Id), ResourceType.DxTexture, new byte[16]));
                s_Bundle.WithChunk(s_Id, new MemoryChunk(s_Textures[s_Id], null, c_NameHash));
            }

            s_Builder.WithBundle(s_Bundle.Build());
        }

        for (var i = 0; i < 4; ++i)
        {
            var s_Id = Id(1000 + i, false);
            s_Sounds[s_Id] = Noise(90_000, 1000 + i);
            s_Builder.WithChunk(s_Id, new MemoryChunk(s_Sounds[s_Id], null, null));
        }

        // One left by an earlier build.
        Directory.CreateDirectory(Path.Join(m_Folder, "Win32/Chunks"));
        File.WriteAllText(Path.Join(m_Folder, c_Chunks + "_5.toc"), "");
        File.WriteAllText(Path.Join(m_Folder, c_Chunks + "_6.toc"), "");
        for (var i = 1; i < 5; ++i)
            File.WriteAllText(Path.Join(m_Folder, $"{c_Chunks}_{i + 1}.toc"), "");

        var s_Result = SplitOutput.Write(s_Builder, m_Folder, c_Level, c_Chunks, null, c_Limit);

        Assert.Equal(c_Level, s_Result.Superbundles[0]);
        Assert.Contains(c_Level + "_2", s_Result.Superbundles);
        Assert.Contains(c_Chunks + "_4", s_Result.Superbundles);
        var s_Files = Directory.GetFiles(m_Folder, "*", SearchOption.AllDirectories);
        Assert.All(s_Files, p_F => Assert.InRange(new FileInfo(p_F).Length, 1, c_Limit));
        Assert.Equal(s_Result.Superbundles.Count * 2, s_Files.Length);
        Assert.Equal(s_Result.Bytes, s_Files.Sum(p_F => new FileInfo(p_F).Length));

        var s_Mounter = new EngineMounter();
        foreach (var s_Name in s_Result.Superbundles)
            s_Mounter.MountStandaloneSuperbundle(s_Name, Path.Join(m_Folder, s_Name + ".sb"), true).GetAwaiter().GetResult();

        Assert.Equal(3, s_Mounter.GetPartitions().Count);
        foreach (var (s_Id, s_Data) in s_Sounds)
            Assert.Equal(s_Data, s_Mounter.ReadChunk(s_Id));

        foreach (var (s_Id, s_Data) in s_Textures)
        {
            // Once whole, for all bundles, and in each bundle from the first mip that is loaded with it.
            Assert.True(s_Mounter.TryGetChunk(s_Id, out var s_Chunk));
            Assert.Equal(s_Data, s_Chunk.Whole().ReadAll());
            var s_Slices = s_Chunk.Variants.Where(p_V => p_V.GetLogicalOffset() != 0).ToList();
            Assert.Single(s_Chunk.Variants, p_V => p_V.GetLogicalOffset() == 0);
            Assert.Equal(s_Id.Equals(Id(1, p_Compressed)) ? 3 : 1, s_Slices.Count);
            foreach (var s_Slice in s_Slices)
            {
                Assert.Equal(131_072u, s_Slice.GetLogicalOffset());
                Assert.Equal(p_Compressed ? 0u : 131_072u, s_Slice.GetRangeStart());
                Assert.Equal(s_Data[131_072..], s_Slice.ReadAll());
                if (!p_Compressed)
                    Assert.Equal((uint)s_Data.Length, s_Slice.GetRangeEnd());
                else if (p_Cas)
                    Assert.Equal((uint)Stored(s_Slice), s_Slice.GetRangeEnd());
            }
        }
    }

    [Fact]
    public void WhatTheGameReadsBeforeAModCanMountStaysInTheFirst()
    {
        var s_Builder = SuperbundleBuilder.Create(EngineType.Frostbite2_0, c_Level, true);
        foreach (var (s_Name, s_Size) in new[] { ("", 90_000), ("/../Content", 100_000), ("/../ConquestLarge", 90_000), ("_loading_music", 50_000), ("_uiloadingmp", 50_000) })
            s_Builder.WithBundle(BundleBuilder.Create(c_Level + s_Name).WithPartition("yard/" + s_Size + s_Name.Trim('/', '.'), new MemoryObject(Noise(s_Size, s_Name.Length))).Build());

        Assert.Equal([c_Level, c_Level + "_2"], SplitOutput.Write(s_Builder, m_Folder, c_Level, c_Chunks, null, 250_000).Superbundles);
        var s_First = new EngineMounter();
        s_First.MountStandaloneSuperbundle(c_Level, Path.Join(m_Folder, c_Level + ".sb"), true).GetAwaiter().GetResult();
        Assert.Contains("yard/50000_loading_music", s_First.GetPartitions().Keys);
        Assert.Contains("yard/50000_uiloadingmp", s_First.GetPartitions().Keys);
        Assert.Contains("yard/90000", s_First.GetPartitions().Keys);
    }

    [Fact]
    public void LevelsShareWhatIsInTheirCatalog()
    {
        const long c_FileLimit = 250_000;
        var s_Path = Path.Join(m_Folder, "shared", "yard.cat");
        var s_Sizes = new List<long>();
        foreach (var s_Level in new[] { "One", "Two" })
        {
            // The second build finds what the first one saved.
            using var s_Store = new CasStore(s_Path, c_FileLimit);
            var s_Name = "Win32/" + s_Level;
            var s_Builder = SuperbundleBuilder.Create(EngineType.Frostbite2_0, s_Name, true).WithPayloadStore(s_Store)
                .WithBundle(BundleBuilder.Create(s_Name)
                    .WithPartition("yard/" + s_Level, new MemoryObject(Noise(90_000, s_Level.Length + s_Level[0])))
                    .WithPartition("yard/shared", new MemoryObject(Noise(100_000, 1)))
                    .WithResource("yard/lights", new MemoryResource("yard/lights", Noise(50_000, 2), ResourceType.EnlightenDatabase, new byte[16]))
                    .WithChunk(Id(3, false), new MemoryChunk(Noise(40_000, 3), null, c_NameHash)).Build())
                .WithChunk(Id(4, false), new MemoryChunk(Noise(60_000, 4), null, null))
                .WithChunk(Id(5, true), new MemoryChunk(new byte[80_000], null, null));
            Assert.Equal([s_Name, c_Chunks], SplitOutput.Write(s_Builder, m_Folder, s_Name, c_Chunks, null, 50_000).Superbundles);
            s_Store.Save();
            Assert.InRange(new FileInfo(Path.Join(m_Folder, s_Name + ".sb")).Length, 1, 5_000);
            s_Sizes.Add(Directory.GetFiles(m_Folder, "yard_*.cas", SearchOption.AllDirectories).Sum(p_F => new FileInfo(p_F).Length));
        }

        Assert.Equal(90_032, s_Sizes[1] - s_Sizes[0]);
        var s_Catalog = new Catalog(s_Path);
        Assert.Equal(7, s_Catalog.Entries.Count);
        foreach (var s_Hash in s_Catalog.Entries.Keys)
        {
            using var s_Reader = s_Catalog.ReadEntry(s_Hash);
            Assert.Equal(s_Hash, Sha1.FromData(s_Reader.ReadBytes((int)s_Reader.Length)));
        }

        // The chunks are as in the game's own cas superbundles: an empty list of bundles, and the chunks by their hashes in the toc.
        Assert.Equal(Convert.FromHexString("820c0162756e646c657300010000"), File.ReadAllBytes(Path.Join(m_Folder, c_Chunks + ".sb")));
        using var s_TocReader = new RimeReader(File.OpenRead(Path.Join(m_Folder, c_Chunks + ".toc")), Endianness.LittleEndian);
        var s_Toc = new TableOfContents<SuperbundleLayout>(s_TocReader).Layout;
        Assert.True(s_Toc.Cas);
        Assert.Equal([Id(4, false), Id(5, true)], s_Toc.Chunks.Select(p_C => p_C.Id));
        Assert.All(s_Toc.Chunks, p_C => Assert.True(s_Catalog.ContainsEntry(p_C.Sha1!)));
        Assert.Equal(Sha1.FromData(Noise(60_000, 4)), s_Toc.Chunks[0].Sha1);
    }

    [Fact]
    public void ASuperbundleIsTheSameEachTime()
    {
        byte[] Written(string p_Folder, string p_Kind)
        {
            var s_Builder = SuperbundleBuilder.Create(EngineType.Frostbite2_0, c_Chunks).WithChunk(Id(1, false), new MemoryChunk(Noise(1_000, 1), null, null));
            SplitOutput.WriteTogether(s_Builder, Path.Join(m_Folder, p_Folder), c_Chunks);
            return File.ReadAllBytes(Path.Join(m_Folder, p_Folder, c_Chunks + p_Kind));
        }

        Assert.Equal(Written("a", ".sb"), Written("b", ".sb"));
        Assert.Equal(Written("a", ".toc"), Written("b", ".toc"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(new byte[0])]
    public void AResourceWithoutMetadataGetsZeros(byte[]? p_Meta)
    {
        var s_Builder = SuperbundleBuilder.Create(EngineType.Frostbite2_0, c_Level, true)
            .WithBundle(BundleBuilder.Create(c_Level).WithResource("yard/lights", new MemoryResource("yard/lights", Noise(500, 1), ResourceType.EnlightenDatabase, p_Meta)).Build());
        SplitOutput.WriteTogether(s_Builder, m_Folder, c_Level, 200_000);
        var s_Mounter = new EngineMounter();
        s_Mounter.MountStandaloneSuperbundle(c_Level, Path.Join(m_Folder, c_Level + ".sb"), true).GetAwaiter().GetResult();
        Assert.True(s_Mounter.GetResources()["yard/lights"].FirstVariant.TryGetMeta(out var s_Meta));
        Assert.Equal(new byte[16], s_Meta);
    }

    [Fact]
    public void ABundleAboveTheLimitStopsTheBuild()
    {
        var s_Builder = SuperbundleBuilder.Create(EngineType.Frostbite2_0, c_Level, true)
            .WithBundle(BundleBuilder.Create(c_Level).WithPartition("levels/yard/yard", new MemoryObject(Noise(300_000, 1))).Build());
        var s_Error = Assert.Throws<BuildException>(() => SplitOutput.Write(s_Builder, m_Folder, c_Level, c_Chunks, null, 200_000));
        Assert.Equal(BuildError.TooLarge, s_Error.Error.Code);
        Assert.Contains("levels/yard/yard", s_Error.Message);
    }

    [Fact]
    public void ChunksBesideBundlesAreSplitToo()
    {
        var s_Name = c_Chunks;
        var s_Builder = SuperbundleBuilder.Create(EngineType.Frostbite2_0, s_Name)
            .WithBundle(BundleBuilder.Create(s_Name + "_menu").WithPartition("yard/menu", new MemoryObject(Noise(60_000, 1))).Build());
        for (var i = 0; i < 3; ++i)
            s_Builder.WithChunk(Id(i, true), new MemoryChunk(Noise(60_000, i), null, null));

        Assert.Equal([s_Name, s_Name + "_2"], SplitOutput.WriteTogether(s_Builder, m_Folder, s_Name, 150_000).Superbundles);
        var s_Mounter = new EngineMounter();
        foreach (var s_Part in new[] { s_Name, s_Name + "_2" })
            s_Mounter.MountStandaloneSuperbundle(s_Part, Path.Join(m_Folder, s_Part + ".sb"), true).GetAwaiter().GetResult();
        Assert.Single(s_Mounter.GetPartitions());
        for (var i = 0; i < 3; ++i)
            Assert.Equal(Noise(60_000, i), s_Mounter.ReadChunk(Id(i, true)));
    }

    /// <summary>The game takes the names of the loading screen's music and picture from the list.</summary>
    [Fact]
    public void AModListsWhatItsLoadingScreenHas()
    {
        new LevelMod("Yard", "Levels/Yard/Yard", "YARD", ["ConquestLarge0"], [c_Level], Loading: new("sound/yard/music", "Levels/Yard/ui/loading")).Write(m_Folder);
        var s_Script = File.ReadAllText(Path.Join(m_Folder, "ext/Shared/__init__.lua"));
        Assert.Contains("\n\t\t\ts_Screen.loadingMusicPath = 'sound/yard/music'\n\t\t\ts_Screen.loadingImagePath = 'Levels/Yard/ui/loading'\n", s_Script);
        Assert.Contains("TITLE end)\n\tfor l_Index", s_Script);

        new LevelMod("Yard", "Levels/Yard/Yard", "YARD", ["ConquestLarge0"], [c_Level], Loading: new("sound/yard/music", null)).Write(m_Folder);
        Assert.DoesNotContain("loadingImagePath", File.ReadAllText(Path.Join(m_Folder, "ext/Shared/__init__.lua")));
    }

    [Fact]
    public void AModListsAndMountsEverySuperbundle()
    {
        new LevelMod("Yard-1", "Levels/Yard/Yard", "THE BOSS' YARD", ["ConquestLarge0"], [c_Level, c_Level + "_2", c_Chunks, c_Chunks + "_2"],
            new PortRecipe("BF4", "levels/mp/mp_yard/mp_yard", "levels/mp_dock/mp_dock", "ConquestLarge", "", "THE BOSS' YARD", "Yard-1", "Yard", "A=1.5")).Write(m_Folder);

        using var s_Mod = JsonDocument.Parse(File.ReadAllText(Path.Join(m_Folder, "mod.json")));
        Assert.Equal([c_Level, c_Level + "_2", c_Chunks, c_Chunks + "_2"], s_Mod.RootElement.GetProperty("Superbundles").EnumerateArray().Select(p_S => p_S.GetString()));
        var s_Port = Assert.Single(s_Mod.RootElement.GetProperty("Ports").EnumerateArray());
        Assert.Equal(["BF4", "levels/mp/mp_yard/mp_yard", "levels/mp_dock/mp_dock", "ConquestLarge", "", "THE BOSS' YARD", "Yard-1", "Yard", "A=1.5"], s_Port.EnumerateObject().Select(p_P => p_P.Value.GetString()));
        var s_Script = File.ReadAllText(Path.Join(m_Folder, "ext/Shared/__init__.lua"));
        Assert.Contains("'Chunks2', 'Levels/Yard/Yard_2', 'Chunks/Yard', 'Chunks/Yard_2' }", s_Script);
        Assert.Contains("'THE BOSS\\' YARD'", s_Script);
        Assert.DoesNotContain("@", s_Script);
        Assert.DoesNotContain("loading", s_Script);
        Assert.Throws<BuildException>(() => new LevelMod("../x", "Levels/Yard/Yard", "", [], []).Write(m_Folder));
    }

    /// <summary>How many bytes the blocks of a compressed chunk take. The engine waits for a range that ends anywhere else.</summary>
    private static int Stored(IReadableObject p_Chunk)
    {
        using var s_Reader = p_Chunk.GetReader();
        return ((s_Reader as ZlibRimeReader ?? s_Reader.BaseStream as ZlibRimeReader)!).GetRawBytes().Length;
    }

    private static byte[] Noise(int p_Size, int p_Seed)
    {
        var s_Data = new byte[p_Size];
        new Random(p_Seed).NextBytes(s_Data);
        return s_Data;
    }

    private static GUID Id(int p_Number, bool p_Compressed)
    {
        var s_Id = new GUID(new Guid(p_Number, 7, 7, 1, 2, 3, 4, 5, 6, 7, 8));
        s_Id.SetCompressionFlag(p_Compressed);
        return s_Id;
    }

    /// <summary>The header of a texture with three mips, the first of which the engine streams.</summary>
    private static byte[] Header(GUID p_Chunk)
    {
        using var s_Stream = new MemoryStream();
        using var s_Writer = new RimeWriter(s_Stream);
        s_Writer.Write(10u);
        s_Writer.Write(new byte[0x17]);
        s_Writer.Write((byte)1);
        p_Chunk.Serialize(s_Writer);
        foreach (var s_Size in new uint[] { 131_072, 32_768, 8_192 }.Concat(new uint[12]))
            s_Writer.Write(s_Size);
        s_Writer.Write(131_072u + 32_768 + 8_192);
        s_Writer.Write(c_NameHash);
        s_Writer.Flush();
        return s_Stream.ToArray();
    }
}
