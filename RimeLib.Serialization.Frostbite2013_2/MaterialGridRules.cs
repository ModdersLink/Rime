using System;
using System.Collections.Generic;
using System.Reflection;
using Rime.Serialization.Types;
using RimeLib.Serialization.Conversion;
using RimeLib.Frostbite;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>Frostbite 2's material grids, with materials packed by their global index instead of through a container.</summary>
public class MaterialGridRules : Frostbite2_0.MaterialGridRules, IGameInterface
{
    private IContainerTypeResolver m_Types = GameTypes.Default(EngineType.Frostbite2013_2);

    public void UseGame(Assembly p_Types) => m_Types = GameTypes.In(p_Types);

    public Assembly UsedTypes => m_Types.GetType("DataContainer").Assembly;

    public override EngineType[] GetSupportedEngines() => [EngineType.Frostbite2013_2];

    public override bool TryGetPackedMaterial(object p_Value, Func<CtrRefBase, DataContainerBase?> p_Resolve, out uint p_Packed)
    {
        p_Packed = 0;
        if (p_Value is not IMaterialDecl s_Decl)
            return false;

        p_Packed = s_Decl.Packed;
        return true;
    }

    /// <summary>
    /// The two high bytes are global material indices, the property in the highest and the material
    /// below it: in every grid the rows of the first relate damage and penetration only, those of the
    /// second effects, sounds and decals. The low 16 bits are flags. There is no shared material container.
    /// </summary>
    public override IReadOnlyCollection<uint> GetMaterials(uint p_Packed, Func<string, DatabasePartitionBase?> p_Parse)
    {
        var (s_Material, s_Property) = ((p_Packed >> 16) & 0xFF, p_Packed >> 24);
        return s_Material == s_Property ? new[] { s_Material } : new[] { s_Material, s_Property };
    }

    // BF4 ships no material names.
    public override string? GetMaterialName(uint p_Material, Func<string, DatabasePartitionBase?> p_Parse) => null;

    public override bool TryUnpack(uint p_Packed, Func<string, DatabasePartitionBase?> p_Parse, out uint p_Material, out uint p_Property)
    {
        (p_Material, p_Property) = ((p_Packed >> 16) & 0xFF, p_Packed >> 24);
        return true;
    }

    /// <summary>The pair packed as BF4 does, in the two high bytes and no flags, and as a MaterialDecl.</summary>
    public override bool TryPack(uint p_Material, uint p_Property, Func<string, DatabasePartitionBase?> p_Parse, out uint p_Packed, out object p_Value)
    {
        p_Packed = (p_Property & 0xFF) << 24 | (p_Material & 0xFF) << 16;
        var s_Decl = m_Types.Create<IMaterialDecl>();
        s_Decl.Packed = p_Packed;
        p_Value = s_Decl;
        return p_Material <= 0xFF && p_Property <= 0xFF;
    }

    public override PropertyRelation GetRelation(DatabasePartitionBase p_Grid, uint p_Giver, uint p_Taker)
    {
        var s_Grid = (IMaterialGridData)p_Grid.PrimaryInstance;
        var s_Refs = s_Grid.InteractionGrid[Row(s_Grid, p_Giver)].Items[Row(s_Grid, p_Taker)].PhysicsPropertyProperties;
        var s_Related = s_Refs.Where(p_R => !p_R.IsNull()).Select(p_R => p_Grid.FindInstance(p_R.InstanceId)!).ToList();
        return new PropertyRelation(
            s_Related.OfType<IMaterialRelationDamageData>().FirstOrDefault() is { } s_Damage
                ? new DamageRelation(s_Damage.CollisionDamageMultiplier, s_Damage.CollisionDamageThreshold, s_Damage.DamageProtectionMultiplier,
                    s_Damage.DamagePenetrationMultiplier, s_Damage.DamageProtectionThreshold, s_Damage.ExplosionCoverDamageModifier, s_Damage.InflictsDemolitionDamage)
                : null,
            s_Related.OfType<IMaterialRelationPenetrationData>().FirstOrDefault()?.NeverPenetrate);
    }

    public override void AddMaterial(DatabasePartitionBase p_Grid, uint p_Material, uint p_Like) => throw new NotSupportedException();

    public override void SetRelation(DatabasePartitionBase p_Grid, uint p_Giver, uint p_Taker, PropertyRelation p_Relation) => throw new NotSupportedException();

    /// <summary>The row of a material the grid has one for.</summary>
    private static int Row(IMaterialGridData p_Grid, uint p_Material)
    {
        if (p_Material >= p_Grid.MaterialIndexMap.Count || p_Grid.MaterialIndexMap[(int)p_Material] == 0 && p_Material != p_Grid.DefaultMaterialIndex)
            throw new InvalidOperationException($"The grid has no row for material {p_Material}.");
        return (int)p_Grid.MaterialIndexMap[(int)p_Material];
    }

}
