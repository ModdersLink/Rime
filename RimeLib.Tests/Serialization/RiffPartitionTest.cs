using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.Serialization;
using RimeLib.Serialization.Attributes;
using RimeLib.Serialization.Frostbite2021_1;
using RimeLib.Serialization.Frostbite2021_1.Ebx;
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

    private sealed class Resolver : IContainerTypeResolver
    {
        public Type? FindType(string p_Name) => p_Name == nameof(RiffTestData) ? typeof(RiffTestData) : null;
        public Type? FindType(GUID p_TypeGuid) => p_TypeGuid.Equals(s_Type) ? typeof(RiffTestData) : null;
    }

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

    private static DatabasePartition Read(byte[] p_Data) =>
        (DatabasePartition)new PartitionConverter().FromPartitionObject("riff/test", new ChangeEntryTest.BytesVariant(p_Data), new Resolver());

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
}
