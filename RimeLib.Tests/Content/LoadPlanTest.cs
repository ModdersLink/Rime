using System;
using System.IO;
using System.Linq;
using RimeLib.Content.Frostbite.Bundles;
using RimeLib.Content.Frostbite2016_4.Frostbite.Bundles;
using RimeLib.Content.Frostbite2016_4.Frostbite.Cas;
using RimeLib.Content.Frostbite2016_4.Frostbite.Sb;
using RimeLib.IO;
using RimeLib.IO.Conversion;
using Xunit;

namespace RimeLib.Tests.Content;

public sealed class LoadPlanTest
{
    private static readonly LoadPlanEntry[] s_ByNumber =
    [
        new(LoadOperation.File, new CasFileId(1, 0, 2, 3), 0x10, 0x20),
        new(LoadOperation.None, new CasFileId(1, 0, 2, 3), 0x30, 0x40),
    ];

    private static readonly LoadPlanEntry[] s_ByHash =
    [
        new(LoadOperation.DetailedFile | LoadOperation.Delta, new CasFileId(0, 0x873D004A, 0, 3), 0x10, 0x20),
        new(LoadOperation.None, new CasFileId(0, 0x873D004A, 0, 3), 0x30, 0x40),
    ];

    /// <summary>The headers as games have them, up to the first entry.</summary>
    [Theory]
    [InlineData(LoadPlanHeader.Short, false, new uint[] { 0, 0, 52, 2, 32, 32, 32, 0, 0x00010203, 0x10, 0x20 })]
    [InlineData(LoadPlanHeader.Zero, true, new uint[] { 0, 0, 60, 2, 36, 36, 36, 0, 0, 0x0000873D, 0x004A0003, 0x10, 0x20 })]
    [InlineData(LoadPlanHeader.EntryCount, true, new uint[] { 0, 0, 60, 2, 36, 36, 36, 0, 2, 0x0000873D, 0x004A0003, 0x10, 0x20 })]
    public void AHeader_IsWrittenAsItsGameHasIt(LoadPlanHeader p_Header, bool p_ByHash, uint[] p_Start)
    {
        var s_Data = Write(new LoadPlan { Header = p_Header, Entries = p_ByHash ? s_ByHash : s_ByNumber }.Serialize);

        using var s_Reader = new RimeReader(new MemoryStream(s_Data), Endianness.BigEndian);
        Assert.Equal(p_Start, p_Start.Select(_ => s_Reader.ReadUInt32()));
        Assert.Equal(p_ByHash ? [0x84, 0] : new byte[] { 1, 0 }, s_Data[^2..]);
    }

    [Theory]
    [InlineData(LoadPlanHeader.Short, false, false)]
    [InlineData(LoadPlanHeader.Short, false, true)]
    [InlineData(LoadPlanHeader.Zero, true, false)]
    [InlineData(LoadPlanHeader.EntryCount, true, false)]
    [InlineData(LoadPlanHeader.EntryCount, false, true)]
    public void APlan_IsReadAsItWasWritten(LoadPlanHeader p_Header, bool p_ByHash, bool p_HasManifest)
    {
        var s_Plan = new LoadPlan { Header = p_Header, Manifest = p_HasManifest ? [1, 2, 3, 4] : null, Entries = p_ByHash ? s_ByHash : s_ByNumber };

        // Not at the start, as offsets count from the plan
        var s_Data = Write(p_Writer =>
        {
            p_Writer.Write(0L);
            s_Plan.Serialize(p_Writer);
        });

        using var s_Reader = new RimeReader(new MemoryStream(s_Data), Endianness.BigEndian);
        s_Reader.Seek(sizeof(long), SeekOrigin.Begin);
        var s_Read = new LoadPlan(s_Reader);

        Assert.Equal(s_Plan.Header, s_Read.Header);
        Assert.Equal(s_Plan.Manifest, s_Read.Manifest);
        Assert.Equal(s_Plan.Entries, s_Read.Entries);
    }

    [Fact]
    public void APackagesHash_NeedsADetailedFile() =>
        Assert.Throws<InvalidDataException>(() => Write(p_Writer => new CasFileId(0, 1, 0, 1).Serialize(p_Writer, false)));

    [Theory]
    [InlineData(LoadOperation.File | LoadOperation.Crypto)]
    [InlineData(LoadOperation.File | LoadOperation.Delta | LoadOperation.DeltaFile)]
    [InlineData(LoadOperation.File | (LoadOperation)0x20)]
    public void AnOperationThatStoresMore_IsRejected(LoadOperation p_Operation)
    {
        var s_Data = Write(new LoadPlan { Entries = [s_ByNumber[0] with { Operation = p_Operation }] }.Serialize);

        using var s_Reader = new RimeReader(new MemoryStream(s_Data), Endianness.BigEndian);
        Assert.Throws<NotSupportedException>(() => new LoadPlan(s_Reader));
    }

    [Theory]
    [InlineData(ManifestType.PecmEbx, Endianness.BigEndian)]
    [InlineData(ManifestType.ArieEbx, Endianness.BigEndian)]
    [InlineData(ManifestType.PecnEbx, Endianness.LittleEndian)]
    [InlineData(ManifestType.PecnDbx, Endianness.LittleEndian)]
    public void AManifestsHeader_IsReadAsItWasWritten(ManifestType p_Type, Endianness p_Endianness)
    {
        var s_Header = new ManifestHeader(p_Type, p_Endianness, 1, 2, 3, 4, 5, 6);

        using var s_Reader = new RimeReader(new MemoryStream(Write(s_Header.Serialize)));
        Assert.Equal(s_Header, ManifestHeader.Read(s_Reader));
        Assert.Equal(p_Endianness, s_Reader.Endianness);
    }

    private static byte[] Write(Action<RimeWriter> p_Write)
    {
        var s_Stream = new MemoryStream();
        using (var s_Writer = new RimeWriter(s_Stream, Endianness.BigEndian))
            p_Write(s_Writer);
        return s_Stream.ToArray();
    }
}
