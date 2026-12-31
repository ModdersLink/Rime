using System;
using System.Collections.Generic;
using System.Linq;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Conversion;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>
/// What objects, their connections and their assets become in Frostbite 2, which keeps single values where this engine
/// has structs or flags.
/// </summary>
internal static class ObjectRules
{
    public static Conversion.ConversionRules ToFrostbite2 { get; } = new()
    {
        // Frostbite 2's mesh variation redirects are entries without materials, which take the mesh's plain entry's.
        Types = new Dictionary<string, string> { ["MeshVariationDatabaseRedirectEntry"] = "MeshVariationDatabaseEntry" },
        Replaced = p_Partition => Movies.Loop(Starts.Ask(Glides.Replace(Reflections.Replace(Switches.Replace(p_Partition))))),
        Fields = new Dictionary<(string, string), FieldSource>
        {
            [("DebrisClusterData", "ClusterLifetime")] = new("RuntimeClusterLifetime"),
            [("EffectEntityData", "LowEndPc")] = new("Enable.Low"),
            [("EffectEntityData", "MediumPc")] = new("Enable.Medium"),
            [("EffectEntityData", "HighEndPc")] = new("Enable.High"),
            [("EffectEntityData", "MaxInstanceCount")] = new("MaxActiveInstanceCount.High"),
            // Frostbite 2 names a track's keys resource.
            [("TransformPartPropertyTrackData", "ResourceName")] = new("Resource"),
            [("DataBusData", "Descriptor")] = new("Interface"),
            // The bus flags' bits, in the order Frostbite 2 has the fields: bit 1 is set where a
            // connection uses the interface; the others follow from that order.
            [("DataBusData", "NeedNetworkId")] = new("Flags", Bit(0)),
            [("DataBusData", "InterfaceHasConnections")] = new("Flags", Bit(1)),
            [("DataBusData", "AlwaysCreateEntityBusClient")] = new("Flags", Bit(2)),
            [("DataBusData", "AlwaysCreateEntityBusServer")] = new("Flags", Bit(3)),
            [("GameObjectData", "IsEventConnectionTarget")] = new("Flags", Realm(25)),
            [("GameObjectData", "IsPropertyConnectionTarget")] = new("Flags", Realm(27)),
            // Battlefield 3's game configuration, which a level names.
            [("LevelData", "GameConfigurationName")] = new("", _ => "gameconfigurations/game") { Reads = ["GameConfigurationName"] },
        },
        Unwrap = new Dictionary<string, string>
        {
            ["EffectWithSpeedRange"] = "Effect",
            // Frostbite 2 has one value for every quality setting.
            ["QualityScalableFloat"] = "High",
            // Where Frostbite 2 references the shader alone, as decal templates do.
            ["SurfaceShaderInstanceDataStruct"] = "Shader",
        },
        // Each such resource is named after the asset's partition, which is how Frostbite 2 finds it;
        // a GroupHavokAsset's is not.
        NamedResources = new HashSet<string>
        {
            "RigidMeshAsset.MeshSetResource",
            "SkinnedMeshAsset.MeshSetResource",
            "CompositeMeshAsset.MeshSetResource",
            "TextureAsset.Resource",
            "HavokAsset.Resource",
            "EnlightenShaderDatabaseAsset.DatabaseResource",
            "TerrainData.VisualResource",
        },
        // A static model group's external assets line up with its members and part bounds.
        PositionalLists = new HashSet<string> { "GroupHavokAsset.ExternalAssets" },
        // Frostbite 2 has nothing that makes a vector of numbers other objects set.
        Outputs = new Dictionary<string, Func<object, object>>
        {
            ["VecBuilderEntityData"] = p_Builder => p_Builder is IVecBuilderEntityData s_Vec
                ? new Vec4 { x = s_Vec.X, y = s_Vec.Y, z = s_Vec.Z, w = s_Vec.W } : p_Builder,
        },
        // A sub-world's network registry is a partition beside it.
        NetworkRegistrySuffix = "_networkregistry_win32",
    };

    private static Func<object, object> Bit(int p_Bit) => p_Flags => ((ushort)p_Flags & (1 << p_Bit)) != 0;

    /// <summary>
    /// The realms that connect to an object, from the two bits of its flags at <paramref name="p_Shift"/>:
    /// none, client, server or both here, and client, server, both or none in Frostbite 2.
    /// </summary>
    private static Func<object, object> Realm(int p_Shift) => p_Flags => (int)((((uint)p_Flags >> p_Shift) + 3) & 3);
}
