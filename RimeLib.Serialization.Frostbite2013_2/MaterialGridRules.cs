using System;
using System.Collections.Generic;
using Rime.Serialization.Types;
using RimeLib.Serialization.Conversion;
using RimeLib.Frostbite;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>Frostbite 2's material grids, with materials packed by their global index instead of through a container.</summary>
public class MaterialGridRules : Frostbite2_0.MaterialGridRules
{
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
        var s_Decl = Types.Create<IMaterialDecl>();
        s_Decl.Packed = p_Packed;
        p_Value = s_Decl;
        return p_Material <= 0xFF && p_Property <= 0xFF;
    }
}
