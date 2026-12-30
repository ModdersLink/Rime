using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.IO.Conversion;
using RimeLib.Serialization;
using RimeLib.Serialization.Attributes;
using RimeLib.Serialization.Frostbite2013_2;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using RimeLib.Tests.Modding;
using Xunit;

namespace RimeLib.Tests.Serialization;

/// <summary>
/// Frostbite 2013.2 partitions whose descriptors are unusual but occur in Battlefield Hardline. The partitions are put
/// together here, as there is no game data in the repo.
/// </summary>
public class EbxLayoutTest
{
    private const ushort c_ClassFlags = (ushort)FieldType.Class << 4;
    private const ushort c_IntFlags = (ushort)FieldType.Int32 << 4;

    public class LayoutTestData : DataContainerBase
    {
        [ContainerField(8)] public int First { get; set; }
        [ContainerField(12)] public int Second { get; set; }
        [ContainerField(16)] public int Third { get; set; }
    }

    private sealed class Resolver : IContainerTypeResolver
    {
        public Type? FindType(string p_Name) => p_Name == nameof(LayoutTestData) ? typeof(LayoutTestData) : null;
    }

    /// <summary>A partition with one instance whose type has these fields, 4 bytes each, valued 1, 2, 3…</summary>
    private static byte[] Partition(params string[] p_Fields)
    {
        var s_Strings = Encoding.ASCII.GetBytes(string.Concat(new[] { nameof(LayoutTestData) }.Concat(p_Fields).Select(p_Name => p_Name + "\0")));
        Array.Resize(ref s_Strings, (s_Strings.Length + 15) / 16 * 16);
        var s_Size = (ushort)((8 + p_Fields.Length * 4 + 7) / 8 * 8);

        var s_Stream = new MemoryStream();
        using var s_Writer = new RimeWriter(s_Stream);
        s_Writer.WriteNullBytes(64);
        s_Writer.Write(s_Strings);

        for (var i = 0; i < p_Fields.Length; ++i)
        {
            s_Writer.Write(Frostbite.Utils.HashQuick(p_Fields[i]));
            s_Writer.Write(c_IntFlags);
            s_Writer.Write((ushort)0);
            s_Writer.Write(8 + i * 4);
            s_Writer.Write(0);
        }

        s_Writer.Write(Frostbite.Utils.HashQuick(nameof(LayoutTestData)));
        s_Writer.Write(0u);
        s_Writer.Write((byte)p_Fields.Length);
        s_Writer.Write((byte)8);
        s_Writer.Write(c_ClassFlags);
        s_Writer.Write(s_Size);
        s_Writer.Write((ushort)0);

        s_Writer.Write((ushort)0);
        s_Writer.Write((ushort)1);
        s_Writer.Align(16);
        var s_MetaSize = (uint)s_Writer.Position;

        new GUID(new Guid("20000000-0000-0000-0000-000000000000")).Serialize(s_Writer);
        s_Writer.WriteNullBytes(8);
        for (var i = 0; i < p_Fields.Length; ++i)
            s_Writer.Write(i + 1);
        s_Writer.WriteNullBytes((uint)(s_Size - 8 - p_Fields.Length * 4 + 4));
        s_Writer.Align(16);
        var s_PayloadSize = (uint)s_Writer.Position - s_MetaSize;

        s_Writer.Seek(0, SeekOrigin.Begin);
        new StreamingPartitionHeader
        {
            Format = EbxFormat.Frostbite2013_2,
            Magic = 0x0FB2D1CE,
            MetaSize = s_MetaSize,
            PayloadSize = s_PayloadSize,
            RangeCount = 1,
            ExportedRangeCount = 1,
            TypeCount = 1,
            TypeDescriptorCount = 1,
            FieldDescriptorCount = (ushort)p_Fields.Length,
            TypeStringTableSize = (ushort)s_Strings.Length,
            ArrayOffset = s_PayloadSize,
            PartitionGuid = new GUID(new Guid("10000000-0000-0000-0000-000000000000")),
        }.Serialize(s_Writer);
        s_Writer.Flush();
        return s_Stream.ToArray();
    }

    private static DatabasePartitionBase Read(byte[] p_Data) =>
        new PartitionConverter().FromPartitionObject("layout/test", new ChangeEntryTest.BytesVariant(p_Data), new Resolver());

    private static byte[] Write(DatabasePartitionBase p_Partition)
    {
        var s_Stream = new MemoryStream();
        using var s_Writer = new RimeWriter(s_Stream);
        new PartitionGenerator().Generate(p_Partition, s_Writer);
        s_Writer.Flush();
        return s_Stream.ToArray();
    }

    [Theory]
    [InlineData(EbxFormat.Frostbite2_0, Endianness.LittleEndian, 80)]
    [InlineData(EbxFormat.Frostbite2_0, Endianness.BigEndian, 80)]
    [InlineData(EbxFormat.Frostbite2013_2, Endianness.LittleEndian, 56)]
    [InlineData(EbxFormat.Frostbite2013_2, Endianness.BigEndian, 56)]
    public void HeaderTellsItsFormat(EbxFormat p_Format, Endianness p_Endianness, int p_Size)
    {
        var s_Guid = new GUID(new Guid("30000000-0000-0000-0000-000000000000"));
        var s_Stream = new MemoryStream();
        using var s_Writer = new RimeWriter(s_Stream, p_Endianness);
        new StreamingPartitionHeader { Format = p_Format, RangeCount = 2, ExportedRangeCount = 1, TypeCount = 2, ArrayOffset = 7, PartitionGuid = s_Guid }.Serialize(s_Writer);
        s_Writer.Flush();
        Assert.Equal(p_Size, s_Stream.Length);

        s_Stream.Position = 0;
        var s_Header = new StreamingPartitionHeader(new RimeReader(s_Stream, p_Endianness));
        Assert.Equal(p_Format, s_Header.Format);
        Assert.Equal(2u, s_Header.RangeCount);
        Assert.Equal(7u, s_Header.ArrayOffset);
        Assert.Equal(s_Guid, s_Header.PartitionGuid);
    }

    [Fact]
    public void PartitionsWithDifferentVersionsOfAType_KeepTheirOwnLayout()
    {
        var s_Old = Partition("First");
        var s_New = Partition("First", "Second", "Third");

        // Read both before writing either, so each could be written with the other's layout.
        var s_OldRead = Read(s_Old);
        var s_NewRead = Read(s_New);

        Assert.Equal(s_Old, Write(s_OldRead));
        Assert.Equal(s_New, Write(s_NewRead));
        Assert.Equal(3, ((LayoutTestData)Read(Write(s_NewRead)).PrimaryInstance).Third);
    }

    [Theory]
    [InlineData(9, 0x09, 0x04)]
    [InlineData(255, 0xFF, 0x04)]
    [InlineData(256, 0x00, 0x84)]
    [InlineData(423, 0xA7, 0x84)]
    public void FieldCountsAbove255_UseTheTopBitOfTheAlignment(int p_Count, byte p_StoredCount, byte p_StoredAlignment)
    {
        var s_Stream = new MemoryStream();
        var s_Writer = new RimeWriter(s_Stream);
        new TypeDescriptor { Name = "StatEvent", FieldCount = (ushort)p_Count, Alignment = 4 }.Serialize(s_Writer);
        s_Writer.Flush();

        Assert.Equal([p_StoredCount, p_StoredAlignment], s_Stream.ToArray()[8..10]);

        s_Stream.Position = 0;
        var s_Read = new TypeDescriptor(new RimeReader(s_Stream), new Dictionary<uint, string>());
        Assert.Equal(p_Count, s_Read.FieldCount);
        Assert.Equal(4, s_Read.Alignment);
    }

    [Fact]
    public void FieldCountsThatDontFit_Throw()
    {
        var s_Type = new TypeDescriptor { FieldCount = TypeDescriptor.MaxFieldCount + 1 };
        Assert.Throws<NotSupportedException>(() => s_Type.Serialize(new RimeWriter(new MemoryStream())));
    }

    [Fact]
    public void PartitionsReadBefore_DoNotChangeTheLayoutOfNewOnes()
    {
        var s_Library = EbxLayoutLibrary.For(typeof(Rime.Serialization.Venice.Vec3).Assembly, EbxFormat.Frostbite2_0);
        Assert.True(s_Library.TryGet("Asset", out var s_Before));

        var s_Read = s_Library.Register([new TypeDescriptor { Name = "Asset", Alignment = 4, Size = 8 }], []);
        Assert.Equal(8, s_Read["Asset"].Size);

        Assert.True(s_Library.TryGet("Asset", out var s_After));
        Assert.Same(s_Before, s_After);
    }

    /// <summary>The expected values are those in files of Battlefield 3 and 4.</summary>
    [Theory]
    [InlineData(EbxFormat.Frostbite2_0, "Vec3", 16, 16, 0xD029, new[] { 0, 4, 8 })]
    [InlineData(EbxFormat.Frostbite2_0, "ReferenceObjectData", 96, 16, 0x35, new[] { 0, 16, 80, 84, 88, 92, 93 })]
    [InlineData(EbxFormat.Frostbite2013_2, "UnlockToBlueprintBundle", 24, 4, 0x29, new[] { 0, 16, 20 })]
    [InlineData(EbxFormat.Frostbite2013_2, "UIGunmasterScoreboardWidgetData", 136, 4, 0x35, new[] { 8, 56, 60, 64, 68, 72, 76, 80, 84, 88, 104, 120 })]
    public void LayoutsMadeFromClasses_AreThoseOfTheFiles(EbxFormat p_Format, string p_Type, int p_Size, int p_Alignment, int p_Flags, int[] p_Offsets)
    {
        var s_Game = p_Format == EbxFormat.Frostbite2_0 ? typeof(Rime.Serialization.Venice.Vec3).Assembly : typeof(Rime.Serialization.Warsaw.Vec3).Assembly;

        Assert.True(new EbxClassLayouts(s_Game, p_Format).TryGet(p_Type, out var s_Layout));
        Assert.Equal((p_Size, p_Alignment, p_Flags), (s_Layout.Size, s_Layout.Alignment, s_Layout.Flags));
        Assert.Equal(p_Offsets, s_Layout.Fields.Select(p_F => p_F.Offset));
    }
}
