using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using RimeLib.Frostbite.Core;
using RimeLib.IO;
using RimeLib.Serialization;
using RimeLib.Serialization.Attributes;
using RimeLib.Serialization.Frostbite2016_4;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using RimeLib.Serialization.Shared;
using RimeLib.Tests.Modding;
using Xunit;
using PartitionConverter = RimeLib.Serialization.Frostbite2013_2.PartitionConverter;

namespace RimeLib.Tests.Serialization;

/// <summary>Partitions of Frostbite 2016.4, with values that have their type with them.</summary>
public class BoxedValueTest
{
    private const ushort c_ClassFlags = (ushort)FieldType.Class << 4;
    private const ushort c_BoxedFlags = (ushort)FieldType.BoxedValueRef << 4;
    private const ushort c_TypeFlags = (ushort)FieldType.TypeRef << 4;
    private const ushort c_ArrayFlags = (ushort)FieldType.Array << 4;

    [ContainerType(8, 64, c_ClassFlags)]
    public class BoxedTestData : DataContainerBase
    {
        [JsonProperty("$type")] public string JsonType => nameof(BoxedTestData);
        [ContainerField(8, p_Flags: c_TypeFlags)] public TypeRef Type { get; set; } = new();
        [ContainerField(16, p_Flags: c_TypeFlags)] public TypeRef NoType { get; set; } = new();
        [ContainerField(24, p_Flags: c_BoxedFlags)] public BoxedValueRef Value { get; set; } = new();
        [ContainerField(40, p_Flags: c_BoxedFlags)] public BoxedValueRef NoValue { get; set; } = new();
        [ContainerField(56, p_Flags: c_ArrayFlags)] public List<uint> Numbers { get; set; } = [];
    }

    private sealed class Resolver : IContainerTypeResolver
    {
        public Type? FindType(string p_Name) => p_Name == nameof(BoxedTestData) ? typeof(BoxedTestData) : null;
    }

    private static byte[] Write(DatabasePartitionBase p_Partition)
    {
        var s_Stream = new MemoryStream();
        using var s_Writer = new RimeWriter(s_Stream);
        new PartitionGenerator().Generate(p_Partition, s_Writer);
        s_Writer.Flush();
        return s_Stream.ToArray();
    }

    private static DatabasePartitionBase Read(byte[] p_Data) => new PartitionConverter().FromPartitionObject("boxed/test", new ChangeEntryTest.BytesVariant(p_Data), new Resolver());

    public static TheoryData<FieldType, object> Values => new()
    {
        { FieldType.Boolean, true },
        { FieldType.Int32, -5 },
        { FieldType.UInt64, 1UL << 40 },
        { FieldType.Float32, 2.5f },
        { FieldType.CString, "text" },
    };

    [Theory]
    [MemberData(nameof(Values))]
    public void ABoxedValue_KeepsItsType(FieldType p_Kind, object p_Value)
    {
        var s_Id = new GUID(new Guid("20000000-0000-0000-0000-000000000000"));
        var s_Made = new DatabasePartition { PartitionGuid = new GUID(new Guid("10000000-0000-0000-0000-000000000000")), PrimaryInstanceGuid = s_Id };
        s_Made.InstanceMap.Add(new DataContainerId.Guid(s_Id), new BoxedTestData
        {
            Type = new TypeRef { TypeName = "Float32" },
            Value = new BoxedValueRef { Type = new TypeRef { BasicType = p_Kind }, Value = p_Value },
            Numbers = { 1, 2 },
        });

        var s_File = Write(s_Made);
        Assert.Equal([0xCE, 0xD1, 0xB4, 0x0F], s_File[..4]);

        var s_Read = Read(s_File);
        Assert.Equal(s_File, Write(s_Read));

        var s_Json = new StringReader(s_Read.ToJsonString());
        foreach (var s_Partition in new[] { s_Read, new PartitionConverter().FromJsonStream(s_Json, new Resolver()) })
        {
            var s_Data = (BoxedTestData)s_Partition.Instances.Single();
            Assert.Equal(("Float32", null), (s_Data.Type.TypeName, s_Data.NoType.TypeName));
            Assert.Equal((p_Kind, p_Value), (s_Data.Value.Type.BasicType, s_Data.Value.Value));
            Assert.Null(s_Data.NoValue.Type.BasicType);
            Assert.Null(s_Data.NoValue.Value);
            Assert.Equal([1u, 2u], s_Data.Numbers);
        }
    }

    /// <summary>The expected values are those in files of Battlefront II.</summary>
    [Fact]
    public void ArrayTypes_AreNamedAfterWhatTheyHold()
    {
        var s_Layouts = new EbxClassLayouts(typeof(Rime.Serialization.Walrus.Vec3).Assembly, EbxFormat.Frostbite2016_4);

        Assert.True(s_Layouts.TryGet(nameof(Rime.Serialization.Walrus.Blueprint), out var s_References));
        Assert.True(s_Layouts.TryGet(nameof(Rime.Serialization.Walrus.EntityBusData), out var s_Structs));
        Assert.Equal("DataContainer-Array", s_References.Fields.Single(p_F => p_F.Name == "Objects").TypeKey);
        Assert.Equal("EventConnection-Array", s_Structs.Fields.Single(p_F => p_F.Name == "EventConnections").TypeKey);
    }
}
