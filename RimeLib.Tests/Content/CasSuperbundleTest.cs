using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using RimeLib.Content.Building;
using RimeLib.Content.Frostbite;
using RimeLib.Content.Frostbite.Bundles;
using RimeLib.Content.Frostbite2016_4.Building;
using RimeLib.Content.Frostbite2016_4.Frostbite.Bundles;
using RimeLib.Content.Frostbite2016_4.Frostbite.Cas;
using RimeLib.Content.Frostbite2016_4.Frostbite.Sb;
using RimeLib.Content.Frostbite2016_4.Mounting;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.IO;
using RimeLib.IO.Conversion;
using RimeLib.Toolkit.Building;
using Xunit;

namespace RimeLib.Tests.Content;

/// <summary>Superbundles built for games whose bundles are in cas files.</summary>
public sealed class CasSuperbundleTest : IDisposable
{
    private const string c_Package = "Win32/package";
    private const uint c_PackageHash = 0x873D004A;
    private static readonly GUID s_Chunk = new("11111111-2222-3333-4444-555555555555");

    private readonly string m_Folder = Directory.CreateTempSubdirectory("rime").FullName;
    private readonly byte[] m_Old = Data(1, 100_000);
    private readonly byte[] m_New = Data(2, 200_000);

    private string Game => Path.Join(m_Folder, "game");
    private string Output => Path.Join(m_Folder, "output");

    public void Dispose() => Directory.Delete(m_Folder, true);

    [Theory]
    [InlineData("Data", false)]
    [InlineData("Data", true)]
    [InlineData("Patch", true)]
    public async Task ABuiltSuperbundle_MountsOverTheGame(string p_Root, bool p_IsCompact)
    {
        WriteGame(p_Root, p_IsCompact);
        IEngineMounter s_Game = new CasEngineMounter(EngineType.Frostbite2021_1);
        await s_Game.Mount(Game, true, EngineType.Frostbite2021_1);
        Assert.True(s_Game.TryGetPartition("old", out var s_Old));

        Build(s_Old.FirstVariant);

        // What is of the game is not stored again
        var s_Cas = new FileInfo(Path.Join(Output, p_Root, c_Package, "cas_02.cas"));
        Assert.InRange(s_Cas.Length, m_New.Length, m_New.Length + m_Old.Length / 2);
        Assert.Equal(!p_IsCompact, File.Exists(Path.Join(Output, p_Root, "Win32", "built.sb")));

        Overlay();
        IEngineMounter s_Built = new CasEngineMounter(EngineType.Frostbite2021_1);
        await s_Built.Mount(Game, true, EngineType.Frostbite2021_1);

        Assert.Equal(["win32/built", "win32/old"], s_Built.GetMountedBundles().Order());
        Assert.Equal(["new", "old"], s_Built.GetPartitionsInBundle("win32/built").Order());
        Assert.True(s_Built.TryGetPartition("old", out var s_Kept));
        Assert.All(s_Kept.Variants, p_Variant => Assert.Equal(m_Old, p_Variant.ReadAll()));
        Assert.True(s_Built.TryGetPartition("new", out var s_New));
        Assert.Equal(m_New, s_New.FirstVariant.ReadAll());
        Assert.True(s_Built.TryGetChunk(s_Chunk, out var s_Found));
        Assert.All(s_Found.Variants, p_Variant => Assert.Equal(m_New, p_Variant.ReadAll()));
    }

    [Fact]
    public void AGameListingItsCasFiles_IsToldOfNewOnes()
    {
        WriteGame("Data", true);
        var s_Old = new CasFileId(0, c_PackageHash, 0, 5);
        var s_Path = Path.Join(Game, "Data", "layout.toc");
        var s_Layout = new LayoutUpdate(s_Path);
        s_Layout.AddCasFiles([s_Old]);
        s_Layout.Write(s_Path);

        Build(new MemoryObject(m_Old));

        // Counted on from the listed one, though it isn't installed
        var s_New = s_Old with { Number = 6 };
        Assert.True(File.Exists(Path.Join(Output, "Data", c_Package, s_New.FileName)));
        Assert.Equal([s_Old, s_New], new LayoutUpdate(Path.Join(Output, "Data", "layout.toc")).CasFiles);
    }

    [Fact]
    public void ABuildInTheGamesFolder_IsRejected()
    {
        WriteGame("Data", true);
        var s_Builder = SuperbundleBuilder.Create(EngineType.Frostbite2021_1, "Win32/built").WithCasOutput(new CasOutput(Game, Game + "/", c_Package));
        Assert.Throws<ArgumentException>(() => s_Builder.Build(new MemoryStream(), new MemoryStream()));
    }

    [Fact]
    public void CasFiles_StoreDataOnceAndEndAtTheirMaximumSize()
    {
        using var s_Writer = new CasWriter(Output, new CasFileId(0, 0, 1, 3), 250);
        var s_First = s_Writer.Add(Data(1, 100));
        var s_Second = s_Writer.Add(Data(2, 100));
        var s_Third = s_Writer.Add(Data(3, 100));

        Assert.Equal(s_First, s_Writer.Add(Data(1, 100)));
        Assert.Equal((3, 0u), (s_First.File.Number, s_First.Offset));
        Assert.Equal((3, 100u), (s_Second.File.Number, s_Second.Offset));
        Assert.Equal((4, 0u), (s_Third.File.Number, s_Third.Offset));
        Assert.Equal(["cas_03.cas", "cas_04.cas"], Directory.EnumerateFiles(Output).Select(Path.GetFileName).Order());
    }

    private void Build(IReadableObject p_Old)
    {
        var s_Chunk = new MemoryChunk(m_New, null, null);
        var s_Bundle = BundleBuilder.Create("Win32/built").WithPartition("old", p_Old).WithPartition("new", new MemoryObject(m_New)).WithChunk(CasSuperbundleTest.s_Chunk, s_Chunk).Build();
        var s_Builder = SuperbundleBuilder.Create(EngineType.Frostbite2021_1, "Win32/built").WithBundle(s_Bundle).WithChunk(CasSuperbundleTest.s_Chunk, s_Chunk)
            .WithCasOutput(new CasOutput(Game, Output, c_Package));
        SuperbundleOutput.Write(s_Builder, Output, "Win32/built");
    }

    /// <summary>Lays what was built over the game.</summary>
    private void Overlay()
    {
        foreach (var s_File in Directory.EnumerateFiles(Output, "*", SearchOption.AllDirectories))
        {
            var s_Target = Path.Join(Game, Path.GetRelativePath(Output, s_File));
            Directory.CreateDirectory(Path.GetDirectoryName(s_Target)!);
            File.Copy(s_File, s_Target, true);
        }
    }

    /// <summary>A game with one bundle of one partition.</summary>
    /// <param name="p_IsCompact">Whether its tocs have the plans and the cas files the manifests, as in newer games.</param>
    private void WriteGame(string p_Root, bool p_IsCompact)
    {
        var s_File = new CasFileId((ushort)(p_Root == "Patch" ? 1 : 0), c_PackageHash, 0, 1);
        var s_Folder = Path.Join(Game, p_Root);
        using var s_Cas = new CasWriter(Path.Join(s_Folder, c_Package), s_File);

        var s_Data = s_Cas.AddPacked(m_Old);
        var s_Partition = new PartitionEntry("old", default, (uint)m_Old.Length, s_Data.Hash);
        var s_Manifest = Write(new BundleManifest("", "", ManifestType.PecnEbx, p_IsCompact ? Endianness.LittleEndian : Endianness.BigEndian, [s_Partition], [], []).Serialize);

        var s_DataEntry = new LoadPlanEntry(LoadOperation.DetailedFile, s_Data.File, s_Data.Offset, s_Data.Size);
        LoadPlan s_Plan;
        if (p_IsCompact)
        {
            var s_Stored = s_Cas.Add(s_Manifest);
            s_Plan = new LoadPlan
            {
                Header = LoadPlanHeader.EntryCount,
                Entries = [new LoadPlanEntry(LoadOperation.DetailedFile, s_Stored.File, s_Stored.Offset, s_Stored.Size), s_DataEntry with { Operation = LoadOperation.None }],
            };
        }
        else
        {
            s_Plan = new LoadPlan { Header = LoadPlanHeader.Short, Manifest = s_Manifest, Entries = [s_DataEntry] };
        }

        var s_Toc = new Toc { Flags = p_IsCompact ? TocFlags.HasCompressedNames : TocFlags.None, Bundles = [new TocBundle("Win32/old", s_Plan)] };
        using (var s_Sb = new RimeWriter(File.Create(Path.Join(s_Folder, "Win32", "test.sb")), Endianness.BigEndian))
            File.WriteAllBytes(Path.Join(s_Folder, "Win32", "test.toc"), Write(p_Writer => s_Toc.Serialize(p_Writer, TocPacking.Default, p_IsCompact ? null : s_Sb)));

        Assert.True(DbObjectConverter.ToDbObjectBytes(new ContentManifest
        {
            Superbundles = [new() { Name = "Win32/test" }],
            Install = new() { Chunks = [new() { InstallBundle = c_Package, PersistentIndex = unchecked((int)c_PackageHash) }] },
        }, out var s_Layout));
        File.WriteAllBytes(Path.Join(s_Folder, "layout.toc"), s_Layout);
    }

    private static byte[] Write(Action<RimeWriter> p_Write)
    {
        var s_Stream = new MemoryStream();
        using (var s_Writer = new RimeWriter(s_Stream, Endianness.BigEndian))
            p_Write(s_Writer);
        return s_Stream.ToArray();
    }

    private static byte[] Data(int p_Seed, int p_Size)
    {
        var s_Data = new byte[p_Size];
        new Random(p_Seed).NextBytes(s_Data);
        return s_Data;
    }
}
