using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RimeLib.Content.Frostbite.Bundles;
using RimeLib.Content.Frostbite2_0.Frostbite.Cas;
using RimeLib.Content.Frostbite2016_4.Frostbite.Sb;
using RimeLib.Content.Frostbite2016_4.Mounting;
using RimeLib.Content.Mounting;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Codec;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.IO;
using RimeLib.IO.Conversion;
using Xunit;

namespace RimeLib.Tests.Content;

/// <summary>Games whose bundles are in cas files, listed by tocs or by one manifest.</summary>
public sealed class CasEngineMounterTest : IDisposable
{
    private const string c_Package = "Win32/package";
    private const uint c_PackageHash = 0x873D004A;

    private static readonly byte[] s_First = [.. "RIFF"u8, .. new byte[100]];
    private static readonly byte[] s_Second = [.. "RIFF"u8, .. new byte[200]];
    private static readonly GUID s_Chunk = new("11111111-2222-3333-4444-555555555555");

    private readonly string m_Folder = Directory.CreateTempSubdirectory("rime").FullName;
    private ManifestType m_ManifestType = ManifestType.PecmEbx;

    public void Dispose() => Directory.Delete(m_Folder, true);

    [Theory]
    [InlineData(Endianness.BigEndian)]
    [InlineData(Endianness.LittleEndian)]
    public async Task AGameWithOneList_NamesItsBundlesAfterTheirPartitions(Endianness p_Endianness)
    {
        var s_Cas = new MemoryStream();
        var s_FirstPlace = Add(s_Cas, Packed(s_First));
        var s_Bundle = Add(s_Cas, Manifest(p_Endianness, ("Levels/Test/Test", s_First)));
        var s_Unnamed = Add(s_Cas, Manifest(p_Endianness, ("other/thing", s_First)));

        // The package is the second one: the first has no folder
        const uint c_File = 1 << 12;
        var s_List = Write(Endianness.LittleEndian, p_Writer =>
        {
            foreach (var s_Count in new[] { 3, 2, 1 })
                p_Writer.Write(s_Count);

            foreach (var (s_Offset, s_Size) in new[] { s_Bundle, s_Unnamed, s_FirstPlace })
            {
                p_Writer.Write(c_File);
                p_Writer.Write(s_Offset);
                p_Writer.Write((long)s_Size);
            }

            foreach (var (s_Name, s_Index) in new[] { (Frostbite.Utils.HashQuickLowerCase("win32/levels/test/test_bundle"), 0), (0xABCDEFu, 1) })
            {
                p_Writer.Write(s_Name);
                p_Writer.Write(s_Index);
                p_Writer.Write(1);
                p_Writer.Write(0L);
            }

            s_Chunk.Serialize(p_Writer);
            p_Writer.Write(2);
        });
        var (s_ListOffset, s_ListSize) = Add(s_Cas, s_List);

        WriteLayout("Data", new ContentManifest.ManifestLocation { File = (int)c_File, Offset = (int)s_ListOffset, Size = (int)s_ListSize });
        WriteCas("Data", s_Cas);
        WriteCatalog(Sha1.FromData(s_First), s_FirstPlace);

        IEngineMounter s_Mounter = new EngineMounter();
        await s_Mounter.Mount(m_Folder, true, EngineType.Frostbite2016_4);

        Assert.Equal(["win32/00abcdef", "win32/levels/test/test_bundle"], s_Mounter.GetMountedBundles().Order());
        Assert.True(s_Mounter.TryGetPartition("levels/test/test", out var s_Partition));
        Assert.Equal(s_First, Read(s_Partition.FirstVariant));
        Assert.True(s_Mounter.TryGetChunk(s_Chunk, out var s_Found));
        Assert.Equal(s_First, Read(s_Found.FirstVariant));
    }

    [Theory]
    [InlineData(1u, new[] { "win32/a", "win32/b" })]
    [InlineData(0u, new[] { "win32/b" })]
    public async Task APatchedToc_SaysWhetherTheBaseStillCounts(uint p_Flags, string[] p_Bundles)
    {
        WriteLayout("Data", null);
        WriteToc("Data", 0, "Win32/a", 0x101, "a", s_First);
        WriteToc("Patch", p_Flags, "Win32/b", 0x10101, "b", s_Second);

        var s_Mounter = new CasEngineMounter();
        await s_Mounter.Mount(m_Folder, true, EngineType.Frostbite2018_2);

        Assert.Equal(p_Bundles, s_Mounter.GetMountedBundles().Order());
        Assert.True(s_Mounter.TryGetPartition("b", out var s_Partition));
        Assert.Equal(s_Second, Read(s_Partition.FirstVariant));
    }

    [Fact]
    public async Task ATocNamingPackagesByHash_FindsTheirFiles()
    {
        WriteLayout("Data", null, unchecked((int)c_PackageHash));
        WriteToc("Data", 0, "Win32/a", null, "a", s_First);

        var s_Mounter = new CasEngineMounter();
        await s_Mounter.Mount(m_Folder, true, EngineType.Frostbite2021_1);

        Assert.True(s_Mounter.TryGetPartition("a", out var s_Partition));
        Assert.Equal(s_First, Read(s_Partition.FirstVariant));
    }

    /// <summary>64 looks fine as a number of entries in the wrong byte order, too, if the size they take overflows.</summary>
    [Fact]
    public async Task AManifestOf64Entries_IsReadInItsByteOrder()
    {
        WriteLayout("Data", null);
        WriteToc("Data", 0, "Win32/a", 0x101, "a", s_First, 64);

        var s_Mounter = new CasEngineMounter();
        await s_Mounter.Mount(m_Folder, true, EngineType.Frostbite2018_2);

        Assert.Equal(64, s_Mounter.GetPartitions().Count);
    }

    [Theory]
    [InlineData(ManifestType.PecmEbx, false)]
    [InlineData(ManifestType.PecnEbx, false)]
    [InlineData(ManifestType.ArieEbx, false)]
    [InlineData(ManifestType.PecmDbx, true)]
    [InlineData(ManifestType.PecnDbx, true)]
    [InlineData(ManifestType.ArieDbx, true)]
    public async Task AManifestsType_SaysWhatItsPartitionsAre(ManifestType p_Type, bool p_IsDbx)
    {
        m_ManifestType = p_Type;
        WriteLayout("Data", null);
        WriteToc("Data", 0, "Win32/a", 0x101, "a", s_First);

        IEngineMounter s_Mounter = new CasEngineMounter();
        await s_Mounter.Mount(m_Folder, true, EngineType.Frostbite2018_2);

        Assert.Equal(p_IsDbx ? [] : ["a"], s_Mounter.GetPartitions().Keys);
        Assert.Equal(p_IsDbx ? ["a"] : [], s_Mounter.GetDbxPartitions().Keys);
        Assert.Equal(p_IsDbx ? [] : ["a"], s_Mounter.GetPartitionsInBundle("win32/a"));
        Assert.Equal(p_IsDbx ? ["a"] : [], s_Mounter.GetDbxPartitionsInBundle("win32/a"));
    }

    [Fact]
    public async Task AManifestOfAnUnknownType_IsRejected()
    {
        m_ManifestType = ManifestType.SpecEbx;
        WriteLayout("Data", null);
        WriteToc("Data", 0, "Win32/a", 0x101, "a", s_First);

        var s_Mounter = new CasEngineMounter();
        await s_Mounter.Mount(m_Folder, false, EngineType.Frostbite2018_2);
        await s_Mounter.MountSuperbundle("win32/test", false);

        var s_Error = await Assert.ThrowsAsync<InvalidDataException>(() => s_Mounter.MountBundle("win32/a"));
        Assert.Contains("unknown type (", s_Error.Message);
    }

    /// <summary>A toc with one bundle, whose sb file has its manifest. Its partitions all have the same data.</summary>
    /// <param name="p_File">The cas file as earlier games name it; none for one of the package with a hash.</param>
    private void WriteToc(string p_Root, uint p_Flags, string p_Bundle, uint? p_File, string p_Partition, byte[] p_Data, int p_Count = 1)
    {
        const int c_HeaderSize = 12 * sizeof(uint);
        const int c_BundleHeaderSize = 5 * sizeof(uint);

        var s_Cas = new MemoryStream();
        var (s_Offset, s_Size) = Add(s_Cas, Packed(p_Data));
        WriteCas(p_Root, s_Cas);

        var s_Manifest = Manifest(Endianness.LittleEndian, (p_Partition, p_Data), p_Count);
        var s_Bundle = Write(Endianness.BigEndian, p_Writer =>
        {
            foreach (var s_Value in new[] { c_BundleHeaderSize, s_Manifest.Length, c_BundleHeaderSize + s_Manifest.Length, p_Count, c_BundleHeaderSize + s_Manifest.Length + p_Count })
                p_Writer.Write(s_Value);

            p_Writer.Write(s_Manifest);
            p_Writer.Write([(byte)(p_File != null ? 1 : 0x80), .. new byte[p_Count - 1]]);

            if (p_File != null)
            {
                p_Writer.Write(p_File.Value);
            }
            else
            {
                p_Writer.Write((ushort)0);
                p_Writer.Write(c_PackageHash);
                p_Writer.Write((ushort)1);
            }

            for (var i = 0; i < p_Count; ++i)
            {
                p_Writer.Write(s_Offset);
                p_Writer.Write(s_Size);
            }
        });

        var s_Toc = Write(Endianness.BigEndian, p_Writer =>
        {
            foreach (var s_Value in new uint[] { 0, c_HeaderSize, 1, 0, 0, 0, 0, 0, c_HeaderSize + 16, 0, 0, p_Flags })
                p_Writer.Write(s_Value);

            p_Writer.Write(0u);
            p_Writer.Write((uint)s_Bundle.Length);
            p_Writer.Write(0L);
            p_Writer.Write([.. Encoding.UTF8.GetBytes(p_Bundle), 0]);
        });

        File.WriteAllBytes(Path.Join(m_Folder, p_Root, "Win32", "test.toc"), s_Toc);
        File.WriteAllBytes(Path.Join(m_Folder, p_Root, "Win32", "test.sb"), s_Bundle);
    }

    private byte[] Manifest(Endianness p_Endianness, (string Name, byte[] Data) p_Partition, int p_Count = 1)
    {
        const int c_HeadSize = 8 * sizeof(uint);
        var s_Names = Enumerable.Range(0, p_Count).Select(p_Index => (byte[])[.. Encoding.UTF8.GetBytes(p_Partition.Name + (p_Index > 0 ? p_Index : "")), 0]).ToArray();

        var s_Body = Write(p_Endianness, p_Writer =>
        {
            foreach (var s_Value in new uint[] { (uint)m_ManifestType, (uint)p_Count, (uint)p_Count, 0, 0, (uint)(c_HeadSize + p_Count * (20 + 8)), 0, 0 })
                p_Writer.Write(s_Value);

            for (var i = 0; i < p_Count; ++i)
                Sha1.FromData(p_Partition.Data).Serialize(p_Writer);

            for (var i = 0; i < p_Count; ++i)
            {
                p_Writer.Write((uint)s_Names.Take(i).Sum(p_Name => p_Name.Length));
                p_Writer.Write((uint)p_Partition.Data.Length);
            }

            foreach (var s_Name in s_Names)
                p_Writer.Write(s_Name);
        });

        return [.. Write(Endianness.BigEndian, p_Writer => p_Writer.Write(s_Body.Length)), .. s_Body];
    }

    private void WriteLayout(string p_Root, ContentManifest.ManifestLocation? p_Manifest, int? p_PackageHash = null)
    {
        Directory.CreateDirectory(Path.Join(m_Folder, p_Root));
        Assert.True(DbObjectConverter.ToDbObjectBytes(new ContentManifest
        {
            Superbundles = [new() { Name = "Win32/test" }],
            Install = new() { Chunks = p_Manifest != null ? [new(), new() { InstallBundle = c_Package }] : [new() { InstallBundle = "Win32/none" }, new() { InstallBundle = c_Package, PersistentIndex = p_PackageHash }] },
            Manifest = p_Manifest,
        }, out var s_Layout));
        File.WriteAllBytes(Path.Join(m_Folder, p_Root, "layout.toc"), s_Layout);
    }

    private void WriteCas(string p_Root, MemoryStream p_Cas)
    {
        Directory.CreateDirectory(Path.Join(m_Folder, p_Root, c_Package));
        File.WriteAllBytes(Path.Join(m_Folder, p_Root, c_Package, "cas_01.cas"), p_Cas.ToArray());
    }

    private void WriteCatalog(Sha1 p_Hash, (uint Offset, uint Size) p_Place) => File.WriteAllBytes(Path.Join(m_Folder, "Data", c_Package, "cas.cat"), Write(Endianness.LittleEndian, p_Writer =>
    {
        p_Writer.Write(Catalog.c_Nyan);
        p_Writer.Write(Catalog.c_Nyan);
        p_Writer.Write(1);
        p_Writer.Write(0);
        p_Hash.Serialize(p_Writer);
        p_Writer.Write(p_Place.Offset);
        p_Writer.Write(p_Place.Size);
        p_Writer.Write(0);
        p_Writer.Write(1);
    }));

    private static (uint Offset, uint Size) Add(MemoryStream p_Cas, byte[] p_Data)
    {
        var s_Offset = (uint)p_Cas.Position;
        p_Cas.Write(p_Data);
        return (s_Offset, (uint)p_Data.Length);
    }

    private static byte[] Write(Endianness p_Endianness, Action<RimeWriter> p_Write)
    {
        var s_Stream = new MemoryStream();
        using (var s_Writer = new RimeWriter(s_Stream, p_Endianness))
            p_Write(s_Writer);
        return s_Stream.ToArray();
    }

    private static byte[] Packed(byte[] p_Data)
    {
        var s_Stream = new MemoryStream();
        using (var s_Writer = new CodecRimeWriter(s_Stream, new CodecSettings { Method = CodecMethod.Zlib }))
            s_Writer.Write(p_Data);
        return s_Stream.ToArray();
    }

    private static byte[] Read(IObjectVariant p_Variant)
    {
        using var s_Reader = p_Variant.GetReader();
        return s_Reader.ReadBytes((int)s_Reader.Length);
    }
}
