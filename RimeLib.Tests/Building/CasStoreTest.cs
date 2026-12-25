using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using RimeLib.Content.Frostbite2_0.Building;
using RimeLib.Content.Frostbite2_0.Frostbite.Cas;
using RimeLib.Frostbite.Core;
using Xunit;

namespace RimeLib.Tests.Building;

/// <summary>A catalog that several builds add to.</summary>
public sealed class CasStoreTest : IDisposable
{
    private readonly string m_Folder = Directory.CreateTempSubdirectory("rime_cas_").FullName;

    private string CatPath => Path.Join(m_Folder, "maps.cat");

    public void Dispose() => Directory.Delete(m_Folder, true);

    private static byte[] Data(byte p_Value, int p_Size = 100) => Enumerable.Repeat(p_Value, p_Size).ToArray();

    private void Build(params byte[] p_Values)
    {
        using var s_Store = new CasStore(CatPath, 300);
        foreach (var s_Value in p_Values)
            s_Store.Add(Sha1.FromData(Data(s_Value)), Data(s_Value));
        s_Store.Save();
    }

    private string[] Files() => Directory.GetFiles(m_Folder).Select(p_F => Path.GetFileName(p_F)).Order(StringComparer.Ordinal).ToArray();

    private void AssertHas(params byte[] p_Values)
    {
        var s_Catalog = new Catalog(CatPath);
        Assert.Equal(p_Values.Length, s_Catalog.Entries.Count);
        foreach (var s_Value in p_Values)
        {
            using var s_Reader = s_Catalog.ReadEntry(Sha1.FromData(Data(s_Value)));
            Assert.Equal(Data(s_Value), s_Reader.ReadBytes((int)s_Reader.Length));
        }
    }

    private void AssertHasHeaders(string p_Name = "maps.cat")
    {
        foreach (var s_Entry in new Catalog(Path.Join(m_Folder, p_Name)).Entries.Values)
        {
            Assert.NotEqual(0u, s_Entry.FileOffset);
            var s_File = File.ReadAllBytes(Path.Join(m_Folder, Catalog.CasName(p_Name, s_Entry.FileNumber)));
            Assert.Equal([0xFA, 0xCE, 0x0F, 0xF0, .. s_Entry.Hash.Hash, .. BitConverter.GetBytes(s_Entry.FileSize), 0, 0, 0, 0], s_File[((int)s_Entry.FileOffset - 32)..(int)s_Entry.FileOffset]);
        }
    }

    [Fact]
    public void PayloadsHaveHeadersAsInTheGame()
    {
        Build(1, 2, 3);
        AssertHasHeaders();
        Merge(CatPath, 1000);
        AssertHasHeaders();
        AssertHas(1, 2, 3);

        var s_Writer = new CasCatalogWriter();
        s_Writer.Add(Data(1));
        s_Writer.Add(Data(2));
        s_Writer.Write(m_Folder);
        AssertHasHeaders("cas.cat");
    }

    /// <summary>The game takes a range that begins at 0 for one in memory.</summary>
    [Fact]
    public void WhatIsAtTheStartOfAFileIsAddedAgain()
    {
        File.WriteAllBytes(Path.Join(m_Folder, "maps_01.cas"), [.. Data(1), .. Data(2)]);
        File.WriteAllBytes(Path.Join(m_Folder, "maps_02.cas"), Data(3));
        CasCatalogWriter.WriteCatalog(CatPath, new[] { (1, 1u, 0u), (2, 1u, 100u), (3, 2u, 0u) }.Select(p_E =>
            new CatalogEntry(null!) { Hash = Sha1.FromData(Data((byte)p_E.Item1)), FileNumber = p_E.Item2, FileOffset = p_E.Item3, FileSize = 100 }));

        // Until the catalog is replaced, the files that it names stay.
        new CasStore(CatPath).Dispose();
        AssertHas(1, 2, 3);
        Build(1, 2, 3);
        Assert.All(new Catalog(CatPath).Entries.Values, p_E => Assert.NotEqual(0u, p_E.FileOffset));
        AssertHas(1, 2, 3);
        Build(3);
        Assert.Equal(["maps.cat", "maps.cat.lock", "maps_01.cas", "maps_03.cas"], Files());
    }

    [Fact]
    public void EachBuildWritesItsOwnFiles()
    {
        Build(1, 2, 3);
        Assert.Equal(["maps.cat", "maps.cat.lock", "maps_01.cas", "maps_02.cas"], Files());
        var s_First = File.GetLastWriteTimeUtc(Path.Join(m_Folder, "maps_02.cas"));

        Build(3, 4);
        Assert.Equal(["maps.cat", "maps.cat.lock", "maps_01.cas", "maps_02.cas", "maps_03.cas"], Files());
        Assert.Equal(132, new FileInfo(Path.Join(m_Folder, "maps_02.cas")).Length);
        Assert.Equal(s_First, File.GetLastWriteTimeUtc(Path.Join(m_Folder, "maps_02.cas")));
        AssertHas(1, 2, 3, 4);

        // With nothing new there is nothing to write.
        var s_Catalog = File.ReadAllBytes(CatPath);
        Build(1, 4);
        Assert.Equal(5, Files().Length);
        Assert.Equal(s_Catalog, File.ReadAllBytes(CatPath));
    }

    [Fact]
    public void ABuildThatStopsChangesNothing()
    {
        Build(1);
        var s_Catalog = File.ReadAllBytes(CatPath);
        using (var s_Store = new CasStore(CatPath))
            s_Store.Add(Sha1.FromData(Data(2)), Data(2));
        Assert.Equal(["maps.cat", "maps.cat.lock", "maps_01.cas"], Files());
        Assert.Equal(s_Catalog, File.ReadAllBytes(CatPath));
    }

    [Fact]
    public void WhatAKilledBuildLeavesIsNotInTheWay()
    {
        Build(1);
        // One was killed while it wrote its files, and another before the catalog knew them.
        File.WriteAllBytes(Path.Join(m_Folder, "maps_02.cas.new"), Data(9));
        File.WriteAllBytes(Path.Join(m_Folder, "maps_02.cas"), Data(8));
        File.WriteAllBytes(CatPath + ".new", Data(7));

        Build(2);
        Assert.Equal(["maps.cat", "maps.cat.lock", "maps_01.cas", "maps_02.cas"], Files());
        AssertHas(1, 2);
    }

    [Fact]
    public void AnotherCatalogsFilesStay()
    {
        Build(1);
        File.WriteAllBytes(Path.Join(m_Folder, "maps_old_01.cas"), Data(8));
        File.WriteAllBytes(Path.Join(m_Folder, "maps_old_02.cas.new"), Data(9));
        Build(2);
        Assert.Equal(["maps.cat", "maps.cat.lock", "maps_01.cas", "maps_02.cas", "maps_old_01.cas", "maps_old_02.cas.new"], Files());
    }

    private static (int, int) Merge(string p_Path, long p_Size)
    {
        using var s_Store = new CasStore(p_Path);
        return s_Store.Merge(p_Size);
    }

    [Fact]
    public void SmallFilesAreMerged()
    {
        for (byte i = 1; i <= 6; i++)
            Build(i);
        Assert.Equal((6, 2), Merge(CatPath, 450));
        Assert.All(new Catalog(CatPath).Entries.Values, p_E => Assert.Contains($"maps_{p_E.FileNumber:D2}.cas", Files()));
        Assert.Equal(["maps.cat", "maps.cat.lock", "maps_07.cas", "maps_08.cas"], Files());
        AssertHas(1, 2, 3, 4, 5, 6);

        // What is merged is not copied again for nothing.
        Assert.Equal((0, 0), Merge(CatPath, 300));
        Build(7);
        Assert.Contains("maps_09.cas", Files());
        AssertHas(1, 2, 3, 4, 5, 6, 7);
    }

    [Fact]
    public void AMergeThatHasNoRoomChangesNothing()
    {
        // The files are sparse, and the entries lie on each other, so they need more room than there is but take none.
        const uint c_Size = 1u << 30;
        for (var i = 1; i <= 2; i++)
        {
            using var s_File = File.Create(Path.Join(m_Folder, $"maps_{i:D2}.cas"));
            s_File.SetLength(c_Size);
        }

        var s_Count = (int)(new DriveInfo(m_Folder).AvailableFreeSpace / c_Size) + 2;
        CasCatalogWriter.WriteCatalog(CatPath, Enumerable.Range(0, 2 * s_Count).Select(p_I =>
            new CatalogEntry(null!) { Hash = Sha1.FromData(BitConverter.GetBytes(p_I)), FileOffset = 32, FileSize = c_Size - 32, FileNumber = (uint)(p_I % 2 + 1) }));
        var s_Before = File.ReadAllBytes(CatPath);
        var s_Error = Assert.Throws<BuildException>(() => Merge(CatPath, long.MaxValue));
        Assert.Contains("not enough free space", s_Error.Message);
        Assert.Equal(["maps.cat", "maps.cat.lock", "maps_01.cas", "maps_02.cas"], Files());
        Assert.Equal(s_Before, File.ReadAllBytes(CatPath));
    }

    [Fact]
    public void AMergeThatStopsLeavesAValidCatalog()
    {
        for (byte i = 1; i <= 3; i++)
            Build(i);
        var s_Old = File.ReadAllBytes(CatPath);
        var s_Files = Enumerable.Range(1, 3).ToDictionary(p_N => Path.Join(m_Folder, $"maps_{p_N:D2}.cas"), p_N => File.ReadAllBytes(Path.Join(m_Folder, $"maps_{p_N:D2}.cas")));
        Merge(CatPath, 1000);
        var s_New = File.ReadAllBytes(CatPath);

        // Before the catalog was replaced: all the files are there, and the old catalog.
        foreach (var (s_Path, s_Data) in s_Files)
            File.WriteAllBytes(s_Path, s_Data);
        File.WriteAllBytes(CatPath, s_Old);
        AssertHas(1, 2, 3);
        Build(1);
        Assert.Equal(["maps.cat", "maps.cat.lock", "maps_01.cas", "maps_02.cas", "maps_03.cas"], Files());

        // After it, before the old files were deleted.
        Merge(CatPath, 1000);
        Assert.Equal(s_New, File.ReadAllBytes(CatPath));
        foreach (var (s_Path, s_Data) in s_Files)
            File.WriteAllBytes(s_Path, s_Data);
        AssertHas(1, 2, 3);
        Build(1);
        Assert.Equal(["maps.cat", "maps.cat.lock", "maps_04.cas"], Files());
        AssertHas(1, 2, 3);
    }

    [Fact]
    public void ManyFilesAreMergedBeforeThereIsNoRoom()
    {
        byte[] s_Values = [.. Enumerable.Range(1, 201).Select(p_V => (byte)p_V)];
        var s_Catalog = new Catalog { Path = CatPath };
        foreach (var s_Value in s_Values)
        {
            using var s_File = File.Create(Path.Join(m_Folder, $"maps_{s_Value:D2}.cas"));
            CasCatalogWriter.WritePayload(s_File, Sha1.FromData(Data(s_Value)), Data(s_Value));
        }

        CasCatalogWriter.WriteCatalog(CatPath, s_Values.Select(p_V => new CatalogEntry(s_Catalog) { Hash = Sha1.FromData(Data(p_V)), FileNumber = p_V, FileOffset = 32, FileSize = 100 }));

        Build(202);
        Assert.Equal(["maps.cat", "maps.cat.lock", "maps_202.cas", "maps_203.cas"], Files());
        AssertHas([.. s_Values, 202]);
    }

    [Fact]
    public void NumbersAreUsedAgainAtTheEnd()
    {
        for (var i = 2; i <= 255; i++)
            File.WriteAllBytes(Path.Join(m_Folder, $"maps_{i:D2}.cas"), []);
        using var s_Store = new CasStore(CatPath, 100);
        s_Store.Add(Sha1.FromData(Data(1)), Data(1));
        Assert.Contains("maps_01.cas.new", Files());
        Assert.Contains("no room left", Assert.Throws<BuildException>(() => s_Store.Add(Sha1.FromData(Data(2)), Data(2))).Message);
    }

    [Fact]
    public void WhatIsLostIsAddedAgain()
    {
        Build(1, 2, 3);
        File.Delete(Path.Join(m_Folder, "maps_02.cas"));
        Build(3);
        AssertHas(1, 2, 3);
    }

    [Fact]
    public async Task OnlyOneBuildAtATimeHasIt()
    {
        var s_Store = new CasStore(CatPath);
        s_Store.Add(Sha1.FromData(Data(1)), Data(1));
        var s_Other = Task.Run(() => Build(1, 2));
        Thread.Sleep(500);
        Assert.False(s_Other.IsCompleted);

        s_Store.Save();
        s_Store.Dispose();
        await s_Other;
        // The second one read the catalog of the first.
        Assert.Equal(132, new FileInfo(Path.Join(m_Folder, "maps_02.cas")).Length);
        AssertHas(1, 2);
    }

    [Fact]
    public async Task ACatalogThatIsBeingReadIsWaitedFor()
    {
        Build(1);
        // A folder stands for a file that cannot be replaced, which there is only on Windows.
        var s_Store = new CasStore(CatPath);
        s_Store.Add(Sha1.FromData(Data(2)), Data(2));
        File.Move(CatPath, CatPath + ".old");
        Directory.CreateDirectory(CatPath);
        var s_Saved = Task.Run(s_Store.Save);
        Thread.Sleep(500);
        Assert.False(s_Saved.IsCompleted);
        Directory.Delete(CatPath);
        await s_Saved;
        s_Store.Dispose();
        AssertHas(1, 2);
    }

    [Fact]
    public void WhatIsNoCatalogIsRefused()
    {
        Assert.Contains("a .cat file", Assert.Throws<BuildException>(() => new CasStore(m_Folder)).Message);
        File.WriteAllBytes(CatPath, Data(5));
        Assert.Contains("cannot be read", Assert.Throws<BuildException>(() => new CasStore(CatPath)).Message);
        // The refusal gave the lock back.
        File.Delete(CatPath);
        Build(1);
        AssertHas(1);
    }
}
