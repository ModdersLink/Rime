using System;
using System.IO;
using System.Linq;
using RimeLib.Content.Frostbite.Bundles;
using RimeLib.Content.Frostbite2016_4.Frostbite.Bundles;
using RimeLib.Content.Frostbite2016_4.Frostbite.Cas;
using RimeLib.Content.Frostbite2016_4.Frostbite.Sb;
using RimeLib.Content.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Frostbite.Db;
using RimeLib.IO;
using RimeLib.IO.Conversion;
using Xunit;

namespace RimeLib.Tests.Content;

/// <summary>Writing tocs and the manifests of bundles.</summary>
public sealed class TocTest
{
    private static readonly CasFileId s_File = new(1, 0, 2, 3);

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(500)]
    public void EveryKey_IsFoundThroughItsTable(int p_Count)
    {
        var s_Keys = Enumerable.Range(0, p_Count).Select(p_Index => LookupTable.GetKey($"Win32/Bundle{p_Index}")).ToArray();
        var (s_Table, s_Order) = LookupTable.Create(s_Keys);

        Assert.Equal(Enumerable.Range(0, p_Count), s_Order.Order());
        Assert.All(s_Order.Index(), p_Place => Assert.Equal(p_Place.Index, LookupTable.Find(s_Table, s_Keys[p_Place.Item])));

        // In the order of its table a list stays as it is
        var (s_SameTable, s_SameOrder) = LookupTable.Create(s_Order.Select(p_Index => s_Keys[p_Index]).ToArray());
        Assert.Equal(s_Table, s_SameTable);
        Assert.Equal(Enumerable.Range(0, p_Count), s_SameOrder);
    }

    /// <summary>The table of the globals.toc of Battle for Neighborville.</summary>
    [Fact]
    public void ATable_IsTheOneOfTheGame()
    {
        var s_Names = new[] { "Win32/systems/frostbitestartupdata", "Win32/gameplay/gameconfigurations/pvz_game", "Win32/default_settings" };
        var (s_Table, s_Order) = LookupTable.Create(s_Names.Select(LookupTable.GetKey).ToArray());

        Assert.Equal([-2, -1, 4], s_Table);
        Assert.Equal([0, 1, 2], s_Order);
    }

    [Fact]
    public void TwoBundlesOfOneName_AreRejected() =>
        Assert.Throws<InvalidDataException>(() => LookupTable.Create([LookupTable.GetKey("Win32/a"), LookupTable.GetKey("win32/A")]));

    [Theory]
    [InlineData(TocFlags.HasCompressedNames, 1, 0x1000)]
    [InlineData(TocFlags.HasCompressedNames | TocFlags.HasBaseBundles, 4, 0)]
    [InlineData(TocFlags.HasBaseChunks, 1, 0)]
    public void AToc_IsReadAsItWasWritten(TocFlags p_Flags, int p_Alignment, int p_PageSize)
    {
        var s_Bundles = Enumerable.Range(0, 60).Select(p_Index => new TocBundle($"Win32/Bundle{p_Index}", Plan(p_Index))).ToArray();
        var s_Chunks = Enumerable.Range(0, 60).Select(p_Index => p_Index % 2 == 0
            ? new TocChunk(Id(p_Index), LoadOperation.File, s_File, (uint)p_Index, 1)
            : new TocChunk(Id(p_Index), LoadOperation.DetailedFile, new CasFileId(0, 0x873D004A, 0, 3), (uint)p_Index, 1)).ToArray();
        var s_Packing = new TocPacking(p_Alignment, p_PageSize);

        var (s_Toc, s_Sb) = Write(new Toc { Flags = p_Flags, Bundles = s_Bundles, Chunks = s_Chunks }, s_Packing);
        var s_Read = Read(s_Toc, s_Sb);

        Assert.Equal(p_Flags, s_Read.Flags);
        Assert.Equal(s_Chunks.OrderBy(p_Chunk => p_Chunk.Offset), s_Read.Chunks.OrderBy(p_Chunk => p_Chunk.Offset));

        // Plans are stored in the order the bundles were given in
        var s_Stored = s_Read.Bundles.OrderBy(p_Bundle => p_Bundle.Offset).ToArray();
        Assert.Equal(s_Bundles.Select(p_Bundle => p_Bundle.Name), s_Stored.Select(p_Bundle => p_Bundle.Name));
        Assert.Equal(s_Bundles.Select(p_Bundle => p_Bundle.Plan!.Entries), s_Stored.Select(p_Bundle => p_Bundle.Plan!.Entries));
        Assert.All(s_Stored, p_Bundle => Assert.Equal(0, p_Bundle.Offset % p_Alignment));
        if (p_PageSize != 0)
            Assert.All(s_Stored, p_Bundle => Assert.Equal(p_Bundle.Offset / p_PageSize, (p_Bundle.Offset + p_Bundle.Size - 1) / p_PageSize));

        var (s_SameToc, s_SameSb) = Write(s_Read, s_Packing);
        Assert.Equal(s_Toc, s_SameToc);
        Assert.Equal(s_Sb, s_SameSb);
    }

    [Theory]
    [InlineData(1, 0x1000, true)]
    [InlineData(1, 0x800, false)]
    public void HowPlansArePlaced_IsOnlyToldIfItIsAKnownWay(int p_Alignment, int p_PageSize, bool p_IsKnown)
    {
        var s_Packing = new TocPacking(p_Alignment, p_PageSize);
        var s_Bundles = Enumerable.Range(0, 200).Select(p_Index => new TocBundle($"Win32/Bundle{p_Index}", Plan(p_Index))).ToArray();
        var (s_Toc, s_Sb) = Write(new Toc { Flags = TocFlags.HasCompressedNames, Bundles = s_Bundles }, s_Packing);
        Assert.Equal(p_IsKnown ? s_Packing : null, TocPacking.Detect(Read(s_Toc, s_Sb)));
    }

    [Fact]
    public void AnEmptyToc_IsReadAsItWasWritten()
    {
        var (s_Toc, _) = Write(new Toc { Flags = TocFlags.HasCompressedNames }, TocPacking.Default);

        Assert.Equal(64, s_Toc.Length);
        Assert.Empty(Read(s_Toc, []).Bundles);
    }

    [Theory]
    [InlineData(ManifestType.PecmEbx, Endianness.BigEndian, 0)]
    [InlineData(ManifestType.PecnEbx, Endianness.BigEndian, 4)]
    [InlineData(ManifestType.PecnEbx, Endianness.LittleEndian, 0)]
    public void AManifest_IsReadAsItWasWritten(ManifestType p_Type, Endianness p_Endianness, int p_Position)
    {
        var s_Hash = Sha1.FromData([1]);
        var s_Payload = new DbObject();
        s_Payload.AddElement(new DbObjectElement("firstMip", 2));

        var s_Manifest = new BundleManifest("Win32/a", "", p_Type, p_Endianness,
            [new("a", default, 1, s_Hash), new("b", default, 2, s_Hash)],
            [new("a", default, 3, s_Hash, (ResourceType)4, [.. Enumerable.Range(0, 16).Select(p_Byte => (byte)p_Byte)], new ResourceRef(5UL))],
            [new(Id(1), 6, default, 7, s_Hash, new ChunkMeta("h32", 8, s_Payload)), new(Id(2), 0, default, 9, s_Hash, new ChunkMeta("h64", 10L, null))]);

        var s_Data = Write(s_Manifest, p_Position);
        if (p_Endianness == Endianness.BigEndian)
            Assert.Equal(0, (p_Position + s_Data.Length) % 16);

        var s_Bundle = new PlacedBundle("Win32/a", () => new PlacedBundle.Content(s_Data, null, new CasLocation[5]));
        var s_Read = new BundleManifest(s_Bundle, "");

        Assert.Equal(s_Manifest.Partitions, s_Read.Partitions);
        Assert.Equal(s_Manifest.Resources[0].Meta, s_Read.Resources[0].Meta);
        Assert.Equal(s_Manifest.Resources[0], s_Read.Resources[0] with { Meta = s_Manifest.Resources[0].Meta });
        Assert.Equal(["h32", "h64"], s_Read.Chunks.Select(p_Chunk => p_Chunk.Meta.HashName));
        Assert.Equal(s_Data, Write(s_Read, p_Position));
    }

    private static GUID Id(int p_Number) => new(new Guid(p_Number, 0x7788, 0x1122, [0x90, 1, 2, 3, 4, 5, 6, 7]));

    private static LoadPlan Plan(int p_Number) => new()
    {
        Header = LoadPlanHeader.EntryCount,
        Entries = [.. Enumerable.Range(0, 10 + p_Number).Select(p_Index => new LoadPlanEntry(p_Index == 0 ? LoadOperation.File : LoadOperation.None, s_File, (uint)p_Index, (uint)p_Number))],
    };

    private static (byte[] Toc, byte[] Sb) Write(Toc p_Toc, TocPacking p_Packing)
    {
        var s_Toc = new MemoryStream();
        var s_Sb = new MemoryStream();
        using (var s_TocWriter = new RimeWriter(s_Toc, Endianness.BigEndian))
        using (var s_SbWriter = new RimeWriter(s_Sb, Endianness.BigEndian))
            p_Toc.Serialize(s_TocWriter, p_Packing, s_SbWriter);
        return (s_Toc.ToArray(), s_Sb.ToArray());
    }

    private static Toc Read(byte[] p_Toc, byte[] p_Sb)
    {
        using var s_Reader = new RimeReader(new MemoryStream(p_Toc), Endianness.BigEndian);
        using var s_Sb = new RimeReader(new MemoryStream(p_Sb), Endianness.BigEndian);
        var s_Toc = new Toc(s_Reader);
        return new Toc { Flags = s_Toc.Flags, Chunks = s_Toc.Chunks, Bundles = Array.ConvertAll(s_Toc.Bundles, p_Bundle => p_Bundle.Plan != null ? p_Bundle : p_Bundle with { Plan = p_Bundle.ReadPlan(s_Sb) }) };
    }

    private static byte[] Write(BundleManifest p_Manifest, int p_Position)
    {
        var s_Stream = new MemoryStream();
        using (var s_Writer = new RimeWriter(s_Stream))
        {
            s_Writer.Write(new byte[p_Position]);
            p_Manifest.Serialize(s_Writer);
        }

        return s_Stream.ToArray()[p_Position..];
    }
}
