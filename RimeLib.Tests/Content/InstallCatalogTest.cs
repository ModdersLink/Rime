using System;
using System.IO;
using System.Linq;
using RimeLib.Content.Frostbite2_0.Frostbite.Cas;
using RimeLib.Content.Frostbite2013_2.Frostbite.Patch;
using RimeLib.Content.Frostbite2013_2.IO;
using RimeLib.Content.Frostbite2013_2.Mounting;
using RimeLib.Content.Frostbite2014_4.Frostbite.Cas;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Codec;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using Xunit;

namespace RimeLib.Tests.Content;

/// <summary>The catalogs of Frostbite 2014.4, one per install package.</summary>
public sealed class InstallCatalogTest : IDisposable
{
    private static readonly byte[] s_First = Data(1);
    private static readonly byte[] s_Second = Data(2);
    private static readonly byte[] s_Changed = Data(3);

    private readonly string m_Folder = Directory.CreateTempSubdirectory("rime").FullName;

    public void Dispose() => Directory.Delete(m_Folder, true);

    [Fact]
    public void APayload_IsReadFromThePackageItIsIn()
    {
        var s_Catalog = new InstallCatalog([Package("a", 1, [(s_First, 0u)]), Package("b", 3, [(s_Second, 0u)])]);

        Assert.Equal(s_First, Read(s_Catalog, s_First));
        Assert.Equal(s_Second, Read(s_Catalog, s_Second));
    }

    [Fact]
    public void APackageThatIsNotInstalled_IsPassedOver()
    {
        var s_Missing = Package("a", 1, [(s_First, 0u)]);
        File.Delete(Path.Join(m_Folder, "a", "cas_01.cas"));

        Assert.Equal(s_First, Read(new InstallCatalog([s_Missing, Package("b", 1, [(s_First, 0u)])]), s_First));
    }

    [Fact]
    public void TheEndOfAChunk_IsNotTakenForAllOfIt()
    {
        var s_Catalog = new InstallCatalog([Package("a", 1, [(s_First, 0x4000u)]), Package("b", 1, [(s_First, 0u)])]);

        Assert.EndsWith("b" + Path.DirectorySeparatorChar + "cas.cat", s_Catalog[Sha1.FromData(s_First)].ContainedCatalog.Path);
    }

    [Fact]
    public void APatchedPayload_IsPutTogether()
    {
        // The first block of the base, then a new one instead of its second.
        var s_Base = Packed(s_First).Concat(Packed(s_Second)).ToArray();
        var s_Delta = Operation(PatchEntryOpType.None, 1).Concat(Operation(PatchEntryOpType.Remove, 1))
            .Concat(Operation(PatchEntryOpType.New, 1)).Concat(Packed(s_Changed)).ToArray();
        var s_Hash = Sha1.FromData(s_Changed);
        var s_Catalog = new InstallCatalog([Package("a", 1, [(s_Base, 0u)]), Package("b", 1, [(s_Delta, 0u)], (s_Hash, Sha1.FromData(s_Base), Sha1.FromData(s_Delta)))]);

        Assert.False(s_Catalog.ContainsEntry(s_Hash));
        Assert.True(s_Catalog.TryGetPatch(s_Hash, out var s_Patch));
        Assert.Equal(s_First.Concat(s_Changed), new CatalogReadable(s_Catalog, s_Hash, true, s_Patch).ReadAll());
    }

    [Fact]
    public void ACatalogOf2013_2_IsReadToo()
    {
        File.WriteAllBytes(Path.Join(m_Folder, "cas_02.cas"), s_First.Concat(s_Second).ToArray());
        var s_Path = Path.Join(m_Folder, "cas.cat");
        using (var s_Writer = new RimeWriter(File.Create(s_Path)))
        {
            s_Writer.Write(Catalog.c_Nyan);
            s_Writer.Write(Catalog.c_Nyan);

            foreach (var (s_Data, s_Offset) in new[] { (s_First, 0u), (s_Second, (uint)s_First.Length) })
            {
                Sha1.FromData(s_Data).Serialize(s_Writer);
                s_Writer.Write(s_Offset);
                s_Writer.Write((uint)s_Data.Length);
                s_Writer.Write(2u);
            }
        }

        var s_Catalog = new InstallCatalog([s_Path]);

        Assert.Equal(s_First, Read(s_Catalog, s_First));
        Assert.Equal(s_Second, Read(s_Catalog, s_Second));
    }

    [Fact]
    public void EncryptedPayloads_ArePassedOver()
    {
        var s_Path = Package("a", 1, [(s_First, 0u)], (Sha1.FromData(s_Changed), Sha1.FromData(s_First), Sha1.FromData(s_Second)));
        var s_Data = File.ReadAllBytes(s_Path);
        File.WriteAllBytes(s_Path, [.. s_Data[..24], .. BitConverter.GetBytes(2), .. new byte[12], .. s_Data[24..^60], .. new byte[2 * 80], .. s_Data[^60..]]);

        var s_Catalog = new InstallCatalog([s_Path]);

        Assert.Equal(s_First, Read(s_Catalog, s_First));
        Assert.Single(s_Catalog.Entries);
        Assert.True(s_Catalog.TryGetPatch(Sha1.FromData(s_Changed), out _));
    }

    [Fact]
    public void ABundleAPatchAddsEmpty_HasNoData()
    {
        using var s_Reader = new RimePatchEntryReader(new RimeReader(new MemoryStream()), new RimeReader(new MemoryStream()));

        Assert.Equal(0, s_Reader.Length);
    }

    [Fact]
    public void ACatalogOfAnotherFormat_IsNotRead()
    {
        var s_Path = Package("a", 1, [(s_First, 0u)]);
        File.AppendAllText(s_Path, "more");

        Assert.Throws<InvalidDataException>(() => new InstallCatalog([s_Path]));
    }

    private static byte[] Data(int p_Seed)
    {
        var s_Data = new byte[0x1000];
        new Random(p_Seed).NextBytes(s_Data);
        return s_Data;
    }

    private static byte[] Read(Catalog p_Catalog, byte[] p_Data)
    {
        using var s_Reader = p_Catalog.ReadEntry(Sha1.FromData(p_Data));
        return s_Reader.ReadBytes((int)s_Reader.Length);
    }

    private static byte[] Packed(byte[] p_Data)
    {
        var s_Stream = new MemoryStream();
        using (var s_Writer = new CodecRimeWriter(s_Stream, new CodecSettings { Method = CodecMethod.Zlib }))
            s_Writer.Write(p_Data);
        return s_Stream.ToArray();
    }

    private static byte[] Operation(PatchEntryOpType p_Type, uint p_Length)
    {
        Assert.True(new PatchEntryOperation { OperationType = p_Type, OperationLength = p_Length }.Serialize(out var s_Data));
        return s_Data;
    }

    private string Package(string p_Name, uint p_File, (byte[] Data, uint LogicalOffset)[] p_Payloads, params (Sha1 Hash, Sha1 Base, Sha1 Delta)[] p_Patches)
    {
        var s_Folder = Directory.CreateDirectory(Path.Join(m_Folder, p_Name)).FullName;
        var s_Path = Path.Join(s_Folder, "cas.cat");
        using var s_Cas = File.Create(Path.Join(s_Folder, $"cas_{p_File:D2}.cas"));
        using var s_Writer = new RimeWriter(File.Create(s_Path));

        s_Writer.Write(Catalog.c_Nyan);
        s_Writer.Write(Catalog.c_Nyan);
        s_Writer.Write((uint)p_Payloads.Length);
        s_Writer.Write((uint)p_Patches.Length);

        foreach (var (s_Data, s_LogicalOffset) in p_Payloads)
        {
            Sha1.FromData(s_Data).Serialize(s_Writer);
            s_Writer.Write((uint)s_Cas.Position);
            s_Writer.Write((uint)s_Data.Length);
            s_Writer.Write(s_LogicalOffset);
            s_Writer.Write(p_File);
            s_Cas.Write(s_Data);
        }

        foreach (var (s_Hash, s_Base, s_Delta) in p_Patches)
        {
            s_Hash.Serialize(s_Writer);
            s_Base.Serialize(s_Writer);
            s_Delta.Serialize(s_Writer);
        }

        return s_Path;
    }
}
