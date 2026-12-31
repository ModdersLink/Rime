using System;
using System.Collections.Generic;
using System.Linq;
using RimeLib.Frostbite;
using RimeLib.Serialization;
using RimeLib.Serialization.Conversion;
using Xunit;
using Bf4Rules = RimeLib.Serialization.Frostbite2013_2.MaterialGridRules;
using Venice = Rime.Serialization.Venice;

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
        public PropertyRelation GetRelation(DatabasePartitionBase p_Grid, uint p_Giver, uint p_Taker) => throw new NotSupportedException();
        public void AddMaterial(DatabasePartitionBase p_Grid, uint p_Material, uint p_Like) => throw new NotSupportedException();
        public void SetRelation(DatabasePartitionBase p_Grid, uint p_Giver, uint p_Taker, PropertyRelation p_Relation) => throw new NotSupportedException();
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
        var s_Data = new Venice.MaterialGridData { InstanceId = new DataContainerId.Guid(new(s_Id)) };
        s_Grid.InstanceMap[new DataContainerId.Guid(s_Id)] = s_Data;

        var s_Mapping = new MaterialMapping(new Named("Default", null, "Concrete", "Armor"), _ => null, s_Grid, _ => null,
            new Named("Default", "Armor", "Brick", "Concrete"), _ => null, []);
        uint Map(uint p_Packed) => s_Mapping.TryMap(p_Packed, out var s_Mapped, out _) ? s_Mapped : uint.MaxValue;

        Assert.Equal(0x03030000u, Map(c_Wall));
        // A property with a name of its own keeps it, beside the material.
        Assert.Equal(0x01030000u, Map(0x03020000));
        // One the rules give a property of the target for becomes that.
        s_Mapping = new MaterialMapping(new Named("Default", null, "Concrete", "Armor"), _ => null, s_Grid, _ => null,
            new Named("Default", "Armor", "Brick", "Concrete"), _ => null, [], new PropertyRules { Same = new Dictionary<uint, uint> { [71] = 72 } });
        Assert.Equal(0x48030000u, Map(c_Wall));
        Assert.Equal([72u], s_Mapping.PropertyMaterials);
    }

    [Fact]
    public void FindsAMaterialWithoutNamesByWhatItPlays()
    {
        // Two metals that play almost the same: the first of one game is the first of the other.
        var s_Match = MaterialMapping.Alike(
            new Dictionary<uint, List<string>> { [2] = ["wood", "splinter"], [3] = ["metal", "spark", "hit", "thin"], [4] = ["metal", "spark", "hit"], [5] = [] },
            new Dictionary<uint, HashSet<string>> { [2] = ["wood"], [4] = ["metal", "spark", "hit"], [5] = ["metal", "spark", "hit", "dent"] });

        Assert.Equal([(2u, 2u), (3u, 4u), (4u, 5u)], s_Match.OrderBy(p_M => p_M.Key).Select(p_M => (p_M.Key, p_M.Value)));
    }

    [Fact]
    public void ExtendsTheGridsOfAnEngineWithoutNames()
    {
        var s_Rules = new Bf4Rules();
        s_Rules.UseGame(typeof(Venice.DataContainer).Assembly);
        var s_Grid = Grid([0, 1, 2, 0], 3);
        s_Rules.AddMaterial(s_Grid, 3, 2);
        s_Rules.SetRelation(s_Grid, 1, 3, Damage(4));

        Assert.Equal(Damage(4), s_Rules.GetRelation(s_Grid, 1, 3));
        Assert.Null(s_Rules.GetRelation(s_Grid, 1, 2).Damage);
    }

    [Fact]
    public void CarriesAPropertyTheTargetHasNoneOfWithItsOwnDamage()
    {
        // BF4: bullets 1 do 2.5 times the damage to 3. BF3: bullets 1 do none to 2, what 3 is like; 4 is free.
        var s_Source = Grid([0, 1, 0, 2, 0], 3);
        m_Bf3.SetRelation(s_Source, 1, 3, Damage(2.5f));
        var s_Target = Grid([0, 1, 2, 0, 0], 3);
        m_Bf3.SetRelation(s_Target, 1, 2, Damage(0));
        m_Bf3.SetRelation(s_Target, 0, 2, Damage(7));

        // Of the two properties the target has none of, only the first is on something converted.
        var s_Packs = new Packs();
        s_Packs.UseGame(typeof(Venice.DataContainer).Assembly);
        var s_Mapping = new MaterialMapping(s_Packs, _ => null, s_Source, _ => null, s_Packs, _ => null, [], new PropertyRules
        {
            Carried = new Dictionary<uint, (uint, uint)> { [3] = (4, 2), [0] = (3, 2) },
            Weapons = new Dictionary<uint, uint> { [1] = 1 },
        });
        Assert.True(s_Mapping.TryMap(0x03000000, out var s_Packed, out _));
        Assert.Equal(0x04000000u, s_Packed);
        s_Mapping.CarryProperties(s_Target);
        Assert.DoesNotContain(3u, m_Bf3.GetMaterials(s_Target));

        Assert.Equal(Damage(2.5f), m_Bf3.GetRelation(s_Target, 1, 4));
        // A weapon the source has none of does to it what it does to what it is like.
        Assert.Equal(Damage(7), m_Bf3.GetRelation(s_Target, 0, 4));
        // The target's own stay as they are.
        Assert.Equal(Damage(0), m_Bf3.GetRelation(s_Target, 1, 2));
        Assert.Throws<InvalidOperationException>(() => m_Bf3.AddMaterial(s_Target, 2, 1));
    }

    /// <summary>Frostbite 2's grids, with materials packed as two bytes rather than through the shared container.</summary>
    private sealed class Packs : RimeLib.Serialization.Frostbite2_0.MaterialGridRules
    {
        // Of no engine, for the registry not to hand it out in place of the real one.
        public override EngineType[] GetSupportedEngines() => [];

        public override string? GetMaterialName(uint p_Material, Func<string, DatabasePartitionBase?> p_Parse) => null;

        public override bool TryUnpack(uint p_Packed, Func<string, DatabasePartitionBase?> p_Parse, out uint p_Material, out uint p_Property)
        {
            (p_Material, p_Property) = ((p_Packed >> 16) & 0xFF, p_Packed >> 24);
            return true;
        }

        public override bool TryPack(uint p_Material, uint p_Property, Func<string, DatabasePartitionBase?> p_Parse, out uint p_Packed, out object p_Value)
        {
            (p_Packed, p_Value) = (p_Property << 24 | p_Material << 16, 0);
            return true;
        }
    }

    private readonly RimeLib.Serialization.Frostbite2_0.MaterialGridRules m_Bf3 = new();

    private static PropertyRelation Damage(float p_Multiplier) => new(new DamageRelation(1, 30, p_Multiplier, 0.75f, 2, 1, true), null);

    /// <summary>A grid of as many rows that relates nothing, with the row of each material.</summary>
    private static DatabasePartitionBase Grid(List<uint> p_Map, int p_Rows)
    {
        var s_Id = Guid.NewGuid();
        var s_Grid = new RimeLib.Serialization.Frostbite2_0.Ebx.DatabasePartition { PartitionGuid = new(s_Id), PrimaryInstanceGuid = new(s_Id) };
        var s_Data = new Venice.MaterialGridData { InstanceId = new DataContainerId.Guid(new(s_Id)), MaterialIndexMap = p_Map };
        for (var i = 0; i < p_Rows; ++i)
        {
            s_Data.MaterialProperties.Add(new());
            s_Data.InteractionGrid.Add(new());
            for (var j = 0; j < p_Rows; ++j)
                s_Data.InteractionGrid[i].Items.Add(new());
        }
        s_Grid.InstanceMap[new DataContainerId.Guid(s_Id)] = s_Data;
        return s_Grid;
    }
}
