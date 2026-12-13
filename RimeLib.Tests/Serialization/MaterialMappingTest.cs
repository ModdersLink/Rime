using System;
using System.Collections.Generic;
using RimeLib.Frostbite;
using RimeLib.Serialization;
using RimeLib.Serialization.Conversion;
using Xunit;
using Bf4Rules = RimeLib.Serialization.Frostbite2013_2.MaterialGridRules;

namespace RimeLib.Tests.Serialization;

public class MaterialMappingTest
{
    /// <summary>Rules packing as BF4's do, with names for some materials.</summary>
    private sealed class Named(params string?[] p_Names) : IMaterialGridRules
    {
        private readonly Bf4Rules m_Packing = new();

        public EngineType[] GetSupportedEngines() => [];
        public string? GetMaterialName(uint p_Material, Func<string, DatabasePartitionBase?> p_Parse) => p_Material < p_Names.Length ? p_Names[p_Material] : null;
        public bool TryUnpack(uint p_Packed, Func<string, DatabasePartitionBase?> p_Parse, out uint p_Material, out uint p_Property) =>
            m_Packing.TryUnpack(p_Packed, p_Parse, out p_Material, out p_Property);
        public bool TryPack(uint p_Material, uint p_Property, Func<string, DatabasePartitionBase?> p_Parse, out uint p_Packed, out object p_Value) =>
            m_Packing.TryPack(p_Material, p_Property, p_Parse, out p_Packed, out p_Value);

        public IReadOnlyCollection<uint> GetMaterials(DatabasePartitionBase p_Grid) => throw new NotSupportedException();
        public int Merge(DatabasePartitionBase p_Target, IReadOnlyList<DatabasePartitionBase> p_Sources, ISet<uint>? p_Materials) => throw new NotSupportedException();
        public IReadOnlyDictionary<(uint, uint), string> Describe(DatabasePartitionBase p_Grid) => throw new NotSupportedException();
        public bool TryGetPackedMaterial(object p_Value, Func<CtrRefBase, DataContainerBase?> p_Resolve, out uint p_Packed) => throw new NotSupportedException();
        public IReadOnlyCollection<uint> GetMaterials(uint p_Packed, Func<string, DatabasePartitionBase?> p_Parse) => throw new NotSupportedException();
    }

    /// <summary>A wall of Operation Locker: material 2, whose row has the effects, and property 71, whose row has damage only.</summary>
    private const uint c_Wall = 0x47028000;

    [Fact]
    public void ReadsThePropertyFromBf4sHighestByte()
    {
        Assert.True(new Bf4Rules().TryUnpack(c_Wall, _ => null, out var s_Material, out var s_Property));
        Assert.Equal((2u, 71u), (s_Material, s_Property));

        Assert.True(new Bf4Rules().TryPack(2, 71, _ => null, out var s_Packed, out _));
        Assert.Equal(c_Wall & 0xFFFF0000, s_Packed);
    }

    [Fact]
    public void MapsAnUnnamedPropertyToItsMaterialsOwn()
    {
        var s_Id = Guid.NewGuid();
        var s_Grid = new RimeLib.Serialization.Frostbite2_0.Ebx.DatabasePartition { PartitionGuid = new(s_Id), PrimaryInstanceGuid = new(s_Id) };
        var s_Data = new fb.MaterialGridData { InstanceId = new DataContainerId.Guid(new(s_Id)) };
        s_Grid.InstanceMap[new(s_Id)] = s_Data;

        var s_Mapping = new MaterialMapping(new Named("Default", null, "Concrete", "Armor"), _ => null, s_Grid, _ => null,
            new Named("Default", "Armor", "Brick", "Concrete"), _ => null, []);
        uint Map(uint p_Packed) => s_Mapping.TryMap(p_Packed, out var s_Mapped, out _) ? s_Mapped : uint.MaxValue;

        Assert.Equal(0x03030000u, Map(c_Wall));
        // A property with a name of its own keeps it, beside the material.
        Assert.Equal(0x01030000u, Map(0x03020000));
    }
}
