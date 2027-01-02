using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Newtonsoft.Json;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.Serialization;
using RimeLib.Serialization.Attributes;
using RimeLib.Serialization.Frostbite2021_1;
using RimeLib.Serialization.Frostbite2021_1.Ebx;
using RimeLib.Serialization.Shared;
using RimeLib.Tests.Modding;
using Xunit;

namespace RimeLib.Tests.Serialization;

/// <summary>Partitions of Frostbite 2021.1, which hold their instances as the game has them in memory.</summary>
public class RiffPartitionTest
{
    private const int c_Instance = 16;

    private static readonly GUID s_Partition = new("10000000-0000-0000-0000-000000000000");
    private static readonly GUID s_Primary = new("20000000-0000-0000-0000-000000000000");
    private static readonly GUID s_Type = new("30000000-0000-0000-0000-000000000000");
    private static readonly GUID s_Unknown = new("40000000-0000-0000-0000-000000000000");

    [ContainerType(8, 24)]
    public class RiffTestBase : DataContainerBase;

    /// <summary>In memory there is something of the game's own in front of the name.</summary>
    [ContainerType(8, 56)]
    public class RiffTestData : RiffTestBase
    {
        [JsonProperty("$type")] public string JsonType => nameof(RiffTestData);
        [ContainerField(24)] public uint Number { get; set; }
        [ContainerField(40)] public string Name { get; set; } = "";
        [ContainerField(48)] public List<ushort> Numbers { get; set; } = [];
        [ContainerField(28)] public bool Flag { get; set; }
    }

    [ContainerType(8, 16), ContainerId("50000000-0000-0000-0000-000000000000")]
    public class RiffWrittenPart
    {
        [ContainerField(0)] public float Weight { get; set; }
        [ContainerField(8)] public List<uint> Ids { get; set; } = [];
    }

    /// <summary>Nothing has a field at 28.</summary>
    [ContainerType(8, 96), ContainerId("60000000-0000-0000-0000-000000000000")]
    public class RiffWrittenData : RiffTestBase
    {
        [JsonProperty("$type")] public string JsonType => nameof(RiffWrittenData);
        [ContainerField(24)] public uint Number { get; set; }
        [ContainerField(32)] public string Name { get; set; } = "";
        [ContainerField(40)] public List<RiffWrittenPart> Parts { get; set; } = [];
        [ContainerField(48)] public BoxedValueRef Value { get; set; } = new();
        [ContainerField(64)] public BoxedValueRef Values { get; set; } = new();
        [ContainerField(80)] public TypeRef Kind { get; set; } = new();
        [ContainerField(88)] public ResourceRef Resource { get; set; }
    }

    /// <summary>One that no partition was read of.</summary>
    [ContainerType(8, 24), ContainerId("70000000-0000-0000-0000-000000000000")]
    public class RiffUnseenData : RiffTestBase;

    /// <summary>What is learned of a type counts for all partitions, so the one with a wrong layout has its own.</summary>
    [ContainerType(8, 32), ContainerId("80000000-0000-0000-0000-000000000000")]
    public class RiffStrayData : RiffTestBase
    {
        [ContainerField(24)] public uint Number { get; set; }
    }

    /// <summary>The game has something of its own in front of the first field.</summary>
    [ContainerType(8, 40), ContainerId("90000000-0000-0000-0000-000000000000")]
    public class RiffGapBase : RiffTestBase
    {
        [ContainerField(32)] public uint Number { get; set; }
    }

    [ContainerType(8, 48), ContainerId("a0000000-0000-0000-0000-000000000000")]
    public class RiffGapData : RiffGapBase
    {
        [ContainerField(40)] public uint Last { get; set; }
    }

    /// <summary>The same as files have it.</summary>
    [ContainerType(8, 40), ContainerId("a0000000-0000-0000-0000-000000000000")]
    public class RiffGapFile : RiffTestBase
    {
        [ContainerField(24)] public uint Number { get; set; }
        [ContainerField(28)] public uint Other { get; set; }
        [ContainerField(32)] public uint Last { get; set; }
    }

    /// <summary>The game doesn't keep the fields in memory.</summary>
    [ContainerType(8, 24), ContainerId("b0000000-0000-0000-0000-000000000000")]
    public class RiffDroppedBase : RiffTestBase
    {
        [ContainerField(0xFFFF)] public bool Flag { get; set; }
        [ContainerField(0xFFFF)] public uint Number { get; set; }
        [ContainerField(0xFFFF)] public bool Last { get; set; }
    }

    [ContainerType(8, 24), ContainerId("c0000000-0000-0000-0000-000000000000")]
    public class RiffDroppedData : RiffDroppedBase;

    [ContainerType(8, 16), ContainerId("0c000000-0000-0000-0000-000000000000")]
    public class RiffLayerSettings
    {
        [ContainerField(0)] public ulong First { get; set; }
        [ContainerField(8)] public ulong Second { get; set; }
    }

    /// <summary>A class files have with fields that have no name.</summary>
    [ContainerType(8, 56)]
    public class RimeLayerEntityData : RiffTestBase
    {
        [ContainerField(24)] public RiffLayerSettings InclusionSettings { get; set; } = new();
        [ContainerField(40)] public List<ushort> Elements { get; set; } = [];
        [ContainerField(48)] public bool Visible { get; set; }
    }

    [ContainerType(8, 64), ContainerId("d0000000-0000-0000-0000-000000000000")]
    public class RiffLayerData : RimeLayerEntityData
    {
        [ContainerField(56)] public uint Number { get; set; }
    }

    /// <summary>The same as files have it.</summary>
    [ContainerType(8, 88), ContainerId("d0000000-0000-0000-0000-000000000000")]
    public class RiffLayerFile : RiffTestBase
    {
        [ContainerField(24)] public RiffLayerSettings InclusionSettings { get; set; } = new();
        [ContainerField(40)] public string Text { get; set; } = "";
        [ContainerField(48)] public List<ushort> Elements { get; set; } = [];
        [ContainerField(56)] public GUID Id { get; set; } = GUID.Empty;
        [ContainerField(72)] public bool Visible { get; set; }
        [ContainerField(80)] public uint Number { get; set; }
    }

    /// <summary>The signature is the game's own.</summary>
    [ContainerType(8, 24), ContainerId("e0000000-0000-0000-0000-000000000000", 8)]
    public class RiffSignedData : RiffDroppedBase;

    [ContainerType(8, 64), ContainerId("f0000000-0000-0000-0000-000000000000", 9)]
    public class RiffSignedLayer : RimeLayerEntityData
    {
        [ContainerField(56)] public uint Number { get; set; }
    }

    /// <summary>The same as files have it.</summary>
    [ContainerType(8, 88), ContainerId("f0000000-0000-0000-0000-000000000000")]
    public class RiffSignedLayerFile : RiffLayerFile;

    /// <summary>The game has something of its own in front of the field.</summary>
    [ContainerType(8, 40), ContainerId("01000000-0000-0000-0000-000000000000", 10)]
    public class RiffSignedGapData : RiffTestBase
    {
        [ContainerField(32)] public uint Number { get; set; }
    }

    /// <summary>The game tells how many interfaces its classes have.</summary>
    [ContainerType(8, 24, Interfaces = 0)]
    public class RiffInterfaceRoot : DataContainerBase;

    /// <summary>The game has something of its own in front of the field, and behind it.</summary>
    [ContainerType(8, 48, Interfaces = 0), ContainerId("02000000-0000-0000-0000-000000000000", 11)]
    public class RiffInterfaceBase : RiffInterfaceRoot
    {
        [ContainerField(32)] public uint Number { get; set; }
    }

    [ContainerType(8, 88, Interfaces = 2), ContainerId("03000000-0000-0000-0000-000000000000", 12)]
    public class RiffInterfaceData : RiffInterfaceBase
    {
        [ContainerField(64)] public bool Flag { get; set; }
        [ContainerField(72)] public List<ushort> Elements { get; set; } = [];
        [ContainerField(84)] public uint Last { get; set; }
    }

    /// <summary>The game has something of its own in front of the field.</summary>
    [ContainerType(8, 16), ContainerId("04000000-0000-0000-0000-000000000000")]
    public class RiffGapPart
    {
        [ContainerField(8)] public uint Number { get; set; }
    }

    [ContainerType(8, 48, Interfaces = 0), ContainerId("05000000-0000-0000-0000-000000000000", 13)]
    public class RiffGapPartData : RiffInterfaceRoot
    {
        [ContainerField(32)] public RiffGapPart Part { get; set; } = new();
    }

    [ContainerType(8, 24), ContainerId("06000000-0000-0000-0000-000000000000", 14)]
    public class RiffVersionData : RiffDroppedBase
    {
        [JsonProperty("$type")] public string JsonType => nameof(RiffVersionData);
    }

    /// <summary>The same with another signature.</summary>
    [ContainerType(8, 24), ContainerId("06000000-0000-0000-0000-000000000000")]
    public class RiffVersionFile : RiffDroppedBase;

    /// <summary>A class files have with more behind its fields.</summary>
    [ContainerType(8, 40), ContainerId("0a000000-0000-0000-0000-000000000000", 16)]
    public class RiffFrontData : RiffTestBase
    {
        [ContainerField(24)] public string Name { get; set; } = "";
        [ContainerField(32)] public uint Number { get; set; }
    }

    /// <summary>The same as files have it.</summary>
    [ContainerType(8, 64), ContainerId("0a000000-0000-0000-0000-000000000000")]
    public class RiffFrontFile : RiffTestBase
    {
        [ContainerField(24)] public string Name { get; set; } = "";
        [ContainerField(32)] public uint Number { get; set; }
        [ContainerField(40)] public List<uint> More { get; set; } = [];
        [ContainerField(48)] public string Text { get; set; } = "";
        [ContainerField(56)] public uint Last { get; set; }
    }

    /// <summary>With more fields, the two can be in another order.</summary>
    [ContainerType(8, 32), ContainerId("0b000000-0000-0000-0000-000000000000", 17)]
    public class RiffAlikeData : RiffTestBase
    {
        [ContainerField(24)] public uint First { get; set; }
        [ContainerField(28)] public uint Second { get; set; }
    }

    /// <summary>The same as files have it.</summary>
    [ContainerType(8, 40), ContainerId("0b000000-0000-0000-0000-000000000000")]
    public class RiffAlikeFile : RiffTestBase
    {
        [ContainerField(24)] public uint First { get; set; }
        [ContainerField(28)] public uint Second { get; set; }
        [ContainerField(32)] public string Text { get; set; } = "";
    }

    private sealed class Resolver : IContainerTypeResolver
    {
        private static readonly Type[] s_Types = [typeof(RiffTestData), typeof(RiffWrittenData), typeof(RiffWrittenPart), typeof(RiffStrayData), typeof(RiffGapData), typeof(RiffDroppedData),
            typeof(RiffLayerData), typeof(RiffSignedData), typeof(RiffSignedLayer), typeof(RiffInterfaceData), typeof(RiffVersionData), typeof(RiffFrontData), typeof(RiffAlikeData)];

        public Type? FindType(string p_Name) => s_Types.FirstOrDefault(p_Type => p_Type.Name == p_Name);
        public Type? FindType(GUID p_TypeGuid) => s_Types.FirstOrDefault(p_Type => GuidOf(p_Type).Equals(p_TypeGuid));
    }

    private static GUID GuidOf(Type p_Type) => p_Type.GetCustomAttribute<ContainerIdAttribute>(false)?.Guid ?? s_Type;

    private static byte[] Bytes(Action<RimeWriter> p_Write)
    {
        var s_Stream = new MemoryStream();
        using (var s_Writer = new RimeWriter(s_Stream))
            p_Write(s_Writer);
        return s_Stream.ToArray();
    }

    /// <summary>A partition of one instance and, behind it, one of a type the game doesn't have.</summary>
    private static byte[] Partition(int p_NameOffset, GUID p_FirstType, int p_Shift = 0)
    {
        const int c_SecondInstance = 80;
        const int c_Numbers = 112;
        const int c_Text = 120;
        var s_Name = c_Instance + p_Shift + p_NameOffset;

        var s_Image = new byte[c_Text + 5];
        void Put(int p_Offset, byte[] p_Bytes) => p_Bytes.CopyTo(s_Image, p_Offset);
        void Point(int p_Offset, int p_Target) => Put(p_Offset, BitConverter.GetBytes((long)(p_Target - p_Offset)));
        Put(0, Bytes(p_Writer => s_Primary.Serialize(p_Writer)));
        Put(c_Instance + p_Shift + 24, BitConverter.GetBytes(7));
        s_Image[c_Instance + p_Shift + 28] = 1;
        Point(s_Name, c_Text);
        Point(s_Name + 8, c_Numbers);
        s_Image[c_SecondInstance] = 1;
        Put(c_Numbers, [3, 0, 4, 0]);
        Put(c_Text, Encoding.UTF8.GetBytes("text"));

        void WriteList(RimeWriter p_Writer, params int[] p_Items)
        {
            p_Writer.Write(p_Items.Length);
            foreach (var s_Item in p_Items)
                p_Writer.Write(s_Item);
        }

        var s_Fixups = Bytes(p_Writer =>
        {
            s_Partition.Serialize(p_Writer);
            p_Writer.Write(2);
            p_FirstType.Serialize(p_Writer);
            s_Unknown.Serialize(p_Writer);
            WriteList(p_Writer, 0, 0);
            p_Writer.Write(1);
            WriteList(p_Writer, c_Instance, c_SecondInstance);
            WriteList(p_Writer, s_Name, s_Name + 8);
            for (var i = 0; i < 4; ++i)
                WriteList(p_Writer);

            foreach (var s_Value in new[] { c_Numbers, c_Text, c_Text, 0 })
                p_Writer.Write(s_Value);
        });

        var s_Extra = Bytes(p_Writer =>
        {
            foreach (var s_Value in new[] { 1, 0, c_Numbers, 2, 0, 0 })
                p_Writer.Write(s_Value);
        });

        var s_Body = Bytes(p_Writer =>
        {
            p_Writer.Write("EBX\0"u8.ToArray());

            // The image starts at the next 16 bytes of the file
            foreach (var (s_Tag, s_Chunk) in new[] { ("EBXD", [.. new byte[12], .. s_Image]), ("EFIX", s_Fixups), ("EBXX", s_Extra) })
            {
                p_Writer.Write(Encoding.ASCII.GetBytes(s_Tag));
                p_Writer.Write(s_Chunk.Length);
                p_Writer.Write(s_Chunk);
                if (s_Chunk.Length % 2 != 0)
                    p_Writer.Write((byte)0);
            }
        });

        return Bytes(p_Writer =>
        {
            p_Writer.Write("RIFF"u8.ToArray());
            p_Writer.Write(s_Body.Length);
            p_Writer.Write(s_Body);
        });
    }

    private static RiffPartition Read(byte[] p_Data) =>
        (RiffPartition)new PartitionConverter().FromPartitionObject("riff/test", new ChangeEntryTest.BytesVariant(p_Data), new Resolver());

    [Theory]
    [InlineData(40, 0)] // Where the game has it in memory
    [InlineData(32, 0)] // Without what the game has in front of it
    [InlineData(40, 8)] // Behind something the game doesn't have in the base
    public void FieldsAreRead_WhereTheFileHasThem(int p_NameOffset, int p_Shift)
    {
        var s_Read = Read(Partition(p_NameOffset, s_Type, p_Shift));
        Assert.Equal((0, 0), (s_Read.UnreadPointers, s_Read.UnlistedPointers));
        Assert.Equal(s_Partition, s_Read.PartitionGuid);
        Assert.Equal((new DataContainerId.Index(1), s_Unknown), Assert.Single(s_Read.SkippedInstances));

        foreach (var s_Copy in new[] { s_Read, new PartitionConverter().FromJsonStream(new StringReader(s_Read.ToJsonString()), new Resolver()) })
        {
            var s_Data = Assert.IsType<RiffTestData>(s_Copy.PrimaryInstance);
            Assert.Equal((7u, true, "text"), (s_Data.Number, s_Data.Flag, s_Data.Name));
            Assert.Equal([3, 4], s_Data.Numbers);
        }
    }

    [Fact]
    public void APartitionOfAnUnknownType_NamesIt()
    {
        var s_Error = Assert.Throws<InvalidDataException>(() => Read(Partition(40, s_Unknown)));
        Assert.Contains(s_Unknown.ToString(), s_Error.Message);
    }

    private static RiffPartition PartitionOf(DataContainerBase p_Primary)
    {
        var s_Result = new RiffPartition { Name = "riff/test", PartitionGuid = s_Partition, PrimaryInstanceGuid = s_Primary };
        p_Primary.InstanceId = new DataContainerId.Guid(s_Primary);
        p_Primary.Partition = s_Result;
        s_Result.AddInstance(p_Primary);
        return s_Result;
    }

    private static RiffPartition ThroughJson(RiffPartition p_Partition) =>
        Assert.IsType<RiffPartition>(new PartitionConverter().FromJsonStream(new StringReader(p_Partition.ToJsonString()), new Resolver()));

    private static byte[] Written(DatabasePartitionBase p_Partition) => Bytes(p_Writer => new PartitionGenerator().Generate(p_Partition, p_Writer));

    /// <summary>A file with a bit of everything, by a game that partitions were read of.</summary>
    private static byte[] WrittenData()
    {
        var s_Game = GameKnowledge.Of(typeof(RiffWrittenData).Assembly);
        s_Game.HasCategories ??= true;
        s_Game.AddSignature(GuidOf(typeof(RiffWrittenData)), 1);
        s_Game.AddSignature(GuidOf(typeof(RiffWrittenPart)), 2);

        return Written(PartitionOf(new RiffWrittenData
        {
            Number = 7,
            Name = "text",
            Parts = [new RiffWrittenPart { Weight = 0.5f, Ids = [1, 2, 3] }, new RiffWrittenPart { Weight = 2 }],
            Value = new BoxedValueRef { Type = new TypeRef { BasicType = FieldType.Int32 }, Value = 5 },
            Values = new BoxedValueRef { Type = new TypeRef { BasicType = FieldType.CString, IsArray = true }, Value = new List<string> { "a", "b" } },
            Kind = new TypeRef { BasicType = FieldType.UInt16, IsArray = true },
            Resource = new ResourceRef(0x1234),
        }));
    }

    [Fact]
    public void WhatIsWritten_IsReadBack()
    {
        var s_File = WrittenData();
        var s_Read = Read(s_File);
        Assert.False(s_Read.IsIncomplete);

        foreach (var s_Copy in new[] { s_Read, new PartitionConverter().FromJsonStream(new StringReader(s_Read.ToJsonString()), new Resolver()) })
        {
            var s_Data = Assert.IsType<RiffWrittenData>(s_Copy.PrimaryInstance);
            Assert.Equal((7u, "text", 0x1234ul), (s_Data.Number, s_Data.Name, s_Data.Resource.Id));
            Assert.Equal([0.5f, 2], s_Data.Parts.Select(p_Part => p_Part.Weight));
            Assert.Equal([1, 2, 3], s_Data.Parts[0].Ids);
            Assert.Empty(s_Data.Parts[1].Ids);
            Assert.Equal((FieldType.Int32, false, (object)5), (s_Data.Value.Type.BasicType!.Value, s_Data.Value.Type.IsArray, s_Data.Value.Value));
            Assert.True(s_Data.Values.Type.IsArray);
            Assert.Equal(["a", "b"], Assert.IsType<List<string>>(s_Data.Values.Value));
            Assert.Equal((FieldType.UInt16, true), (s_Data.Kind.BasicType!.Value, s_Data.Kind.IsArray));
            Assert.Equal(s_File, Written(s_Copy));
        }
    }

    [Fact]
    public void DataTheGameHasNoFieldFor_IsntLostSilently()
    {
        const int c_ImageInFile = 32;
        GameKnowledge.Of(typeof(RiffStrayData).Assembly).AddSignature(GuidOf(typeof(RiffStrayData)), 3);
        var s_File = Written(PartitionOf(new RiffStrayData { Number = 7 }));
        Assert.False(Read(s_File).IsIncomplete);

        s_File[c_ImageInFile + c_Instance + 28] = 1;

        var s_Read = Read(s_File);
        Assert.True(s_Read.IsIncomplete);
        Assert.Throws<NotSupportedException>(() => Written(s_Read));
    }

    [Theory]
    [InlineData(0u, false)]
    [InlineData(9u, true)] // No field is there, wherever the fields are
    public void FieldsAreRead_WhereTheFileLacksWhatTheGameKeepsInFrontOfThem(uint p_Other, bool p_IsIncomplete)
    {
        GameKnowledge.Of(typeof(RiffGapFile).Assembly).AddSignature(GuidOf(typeof(RiffGapFile)), 4);

        var s_Read = Read(Written(PartitionOf(new RiffGapFile { Number = 7, Other = p_Other, Last = 8 })));
        Assert.Equal(p_IsIncomplete, s_Read.IsIncomplete);
        Assert.Throws<NotSupportedException>(() => Written(s_Read));

        if (!p_IsIncomplete)
        {
            var s_Data = Assert.IsType<RiffGapData>(s_Read.PrimaryInstance);
            Assert.Equal((7u, 8u), (s_Data.Number, s_Data.Last));
        }
    }

    [Fact]
    public void FieldsTheGameDoesntKeep_AreBehindTheBase()
    {
        const int c_ImageInFile = 32;
        GameKnowledge.Of(typeof(RiffDroppedData).Assembly).AddSignature(GuidOf(typeof(RiffDroppedData)), 5);

        var s_File = Written(PartitionOf(new RiffDroppedData { Flag = false, Number = 7, Last = true }));
        Assert.Equal([0, 0, 0, 0, 7, 0, 0, 0, 1, 0, 0, 0], s_File[(c_ImageInFile + c_Instance + 24)..][..12]); // As declared, not sorted

        var s_Read = Read(s_File);
        var s_Data = Assert.IsType<RiffDroppedData>(s_Read.PrimaryInstance);
        Assert.Equal((false, 7u, true), (s_Data.Flag, s_Data.Number, s_Data.Last));
        Assert.False(s_Read.IsIncomplete);

        s_File[c_ImageInFile + c_Instance + 32] = 2; // Not a bool
        Assert.True(Read(s_File).IsIncomplete);
    }

    [Fact]
    public void FieldsAreRead_BetweenThoseWithoutAName()
    {
        GameKnowledge.Of(typeof(RiffLayerFile).Assembly).AddSignature(GuidOf(typeof(RiffLayerFile)), 6);

        var s_Read = Read(Written(PartitionOf(new RiffLayerFile { InclusionSettings = new RiffLayerSettings { First = 5 }, Text = "layer", Elements = [3, 4], Id = s_Unknown, Visible = true, Number = 7 })));
        var s_Data = Assert.IsType<RiffLayerData>(s_Read.PrimaryInstance);
        Assert.Equal((5ul, true, 7u), (s_Data.InclusionSettings.First, s_Data.Visible, s_Data.Number));
        Assert.Equal([3, 4], s_Data.Elements);

        // The text and the id have no place to be
        Assert.True(s_Read.IsIncomplete);
        Assert.Throws<NotSupportedException>(() => Written(s_Read));
    }

    /// <summary>Whether a partition's first type has a signature, which is behind the guids.</summary>
    private static bool HasSignature(byte[] p_File, Type p_Type, uint p_Signature)
    {
        byte[] s_Types = [.. Bytes(p_Writer => GuidOf(p_Type).Serialize(p_Writer)), 1, 0, 0, 0, .. BitConverter.GetBytes(p_Signature)];
        return p_File.AsSpan().IndexOf(s_Types) >= 0;
    }

    [Fact]
    public void ATypeNoPartitionWasReadOf_IsWrittenAsTheGameHasIt()
    {
        const int c_EndInFile = 32 + c_Instance + 24;
        var s_Partition = PartitionOf(new RiffSignedData { Flag = true, Number = 7 });
        Assert.Equal(["RiffSignedData: Flag", "RiffSignedData: Number"], new PartitionGenerator().GetLeftOut(s_Partition));

        var s_File = Written(s_Partition);
        Assert.True(HasSignature(s_File, typeof(RiffSignedData), 8));
        Assert.Equal(new byte[8], s_File[c_EndInFile..][..8]);

        var s_Read = Read(s_File);
        var s_Data = Assert.IsType<RiffSignedData>(s_Read.PrimaryInstance);
        Assert.Equal((false, 0u, false), (s_Data.Flag, s_Data.Number, s_Data.Last));
        Assert.False(s_Read.IsIncomplete);
        Assert.Equal(s_File, Written(s_Read));
    }

    [Fact]
    public void FieldsTheGameDoesWithout_ArentWritten()
    {
        GameKnowledge.Of(typeof(RiffSignedLayerFile).Assembly).AddSignature(GuidOf(typeof(RiffSignedLayerFile)), 7);
        var s_File = Written(PartitionOf(new RiffSignedLayerFile { InclusionSettings = new RiffLayerSettings { First = 5 }, Text = "layer", Elements = [3, 4], Id = s_Unknown, Visible = true, Number = 7 }));
        Assert.True(HasSignature(s_File, typeof(RiffSignedLayerFile), 7));

        var s_Read = Read(s_File);
        Assert.False(s_Read.IsIncomplete);

        // The text and the id
        Assert.Single(new PartitionGenerator().GetLeftOut(s_Read));

        var s_Written = Written(s_Read);
        Assert.True(HasSignature(s_Written, typeof(RiffSignedLayer), 9));

        foreach (var s_Copy in new[] { s_Read, Read(s_Written) })
        {
            var s_Data = Assert.IsType<RiffSignedLayer>(s_Copy.PrimaryInstance);
            Assert.Equal((5ul, true, 7u), (s_Data.InclusionSettings.First, s_Data.Visible, s_Data.Number));
            Assert.Equal([3, 4], s_Data.Elements);
        }
    }

    [Theory]
    [InlineData("", false)]
    [InlineData("more", true)]
    public void WhatIsBehindTheFields_IsLeftOut(string p_Text, bool p_IsLeftOut)
    {
        GameKnowledge.Of(typeof(RiffFrontFile).Assembly).AddSignature(GuidOf(typeof(RiffFrontFile)), 18);

        var s_Read = Read(Written(PartitionOf(new RiffFrontFile { Name = "name", Number = 7, Text = p_Text })));
        Assert.False(s_Read.IsIncomplete);
        Assert.Equal(p_IsLeftOut ? [nameof(RiffFrontData)] : [], s_Read.LeftOut);

        var s_File = Written(s_Read);
        Assert.True(HasSignature(s_File, typeof(RiffFrontData), 16));

        foreach (var s_Copy in new[] { s_Read, Read(s_File) })
        {
            var s_Data = Assert.IsType<RiffFrontData>(s_Copy.PrimaryInstance);
            Assert.Equal(("name", 7u), (s_Data.Name, s_Data.Number));
        }
    }

    [Fact]
    public void WhatIsBehindTheFields_IsIncomplete_WhereItIsntSureWhatItIs()
    {
        GameKnowledge.Of(typeof(RiffFrontFile).Assembly).AddSignature(GuidOf(typeof(RiffFrontFile)), 18);
        GameKnowledge.Of(typeof(RiffAlikeFile).Assembly).AddSignature(GuidOf(typeof(RiffAlikeFile)), 19);

        // The elements of a list, a number that could be the field, and fields that could be in another order
        foreach (DataContainerBase s_File in new DataContainerBase[] { new RiffFrontFile { Name = "name", More = [3] }, new RiffFrontFile { Name = "name", Last = 3 }, new RiffAlikeFile { First = 1, Text = "more" } })
            Assert.True(Read(Written(PartitionOf(s_File))).IsIncomplete);
    }

    [Fact]
    public void AType_IsWrittenInTheVersionItsOwnFileHas()
    {
        GameKnowledge.Of(typeof(RiffVersionFile).Assembly).AddSignature(GuidOf(typeof(RiffVersionFile)), 15);
        var s_File = Written(PartitionOf(new RiffVersionFile { Number = 7 }));

        // Another partition has the game's version, and it doesn't matter which was read first
        var s_OfGame = Written(PartitionOf(new RiffVersionData()));
        Assert.True(HasSignature(s_OfGame, typeof(RiffVersionData), 14));
        Assert.Empty(Read(s_OfGame).TypeVersions);

        var s_Read = Read(s_File);
        foreach (var s_Copy in new[] { s_Read, ThroughJson(s_Read) })
        {
            Assert.Equal(15u, s_Copy.TypeVersions[nameof(RiffVersionData)]);
            Assert.Equal(7u, Assert.IsType<RiffVersionData>(s_Copy.PrimaryInstance).Number);
            Assert.Empty(new PartitionGenerator().GetLeftOut(s_Copy));
            Assert.Equal(s_File, Written(s_Copy));
        }
    }

    [Fact]
    public void ATypeWithRoomFilesCanLack_IsOnlyWrittenOnceAPartitionWasReadOfIt()
    {
        Assert.Throws<NotSupportedException>(() => Written(PartitionOf(new RiffSignedGapData { Number = 7 })));

        GameKnowledge.Of(typeof(RiffSignedGapData).Assembly).AddSignature(GuidOf(typeof(RiffSignedGapData)), 10);
        Assert.True(HasSignature(Written(PartitionOf(new RiffSignedGapData { Number = 7 })), typeof(RiffSignedGapData), 10));
    }

    [Fact]
    public void FilesOnlyHaveRoomForInterfaces_InFrontOfAClasssFields()
    {
        const int c_ImageInFile = 32;
        var s_File = Written(PartitionOf(new RiffInterfaceData { Number = 7, Flag = true, Elements = [3, 4], Last = 8 }));
        Assert.True(HasSignature(s_File, typeof(RiffInterfaceData), 12));

        // The base's number, both interfaces, and then the class's own fields
        var s_Instance = s_File.AsSpan(c_ImageInFile + c_Instance);
        Assert.Equal(7, BitConverter.ToInt32(s_Instance[24..]));
        Assert.Equal(new byte[20], s_Instance[28..48].ToArray());
        Assert.Equal(1, s_Instance[48]);
        Assert.Equal(8, BitConverter.ToInt32(s_Instance[64..]));

        var s_Read = Read(s_File);
        Assert.False(s_Read.IsIncomplete);
        var s_Data = Assert.IsType<RiffInterfaceData>(s_Read.PrimaryInstance);
        Assert.Equal((7u, true, 8u), (s_Data.Number, s_Data.Flag, s_Data.Last));
        Assert.Equal([3, 4], s_Data.Elements);
        Assert.Equal(s_File, Written(s_Read));
    }

    [Fact]
    public void AStructWithMoreThanItsFields_LeavesTheLayoutUncertain() =>
        Assert.Throws<NotSupportedException>(() => Written(PartitionOf(new RiffGapPartData())));

    [Fact]
    public void AnInstanceOfAnUnknownType_IsntLostSilently()
    {
        var s_Read = Read(Partition(40, s_Type));

        foreach (var s_Copy in new[] { s_Read, ThroughJson(s_Read) })
        {
            Assert.True(s_Copy.IsIncomplete);
            Assert.Throws<NotSupportedException>(() => Written(s_Copy));
        }
    }

    [Fact]
    public void ATypeNothingHasTheSignatureOf_CantBeWritten()
    {
        var s_Error = Assert.Throws<InvalidOperationException>(() => Written(PartitionOf(new RiffUnseenData())));
        Assert.Contains(GuidOf(typeof(RiffUnseenData)).ToString(), s_Error.Message);
    }
}
