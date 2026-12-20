using System.Text;
using fb;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

/// <summary>
/// The project's placed objects as ReferenceObjectData in WorldPartData of one partition, in placement order. The
/// identifiers are MapEditor's derived guids of its seeds, so a rebuilt project keeps them.
/// </summary>
public class LevelWorld : ILevelWorld
{
    // The engine's entity registration chokes on one huge part.
    const int c_ObjectsPerPart = 250;

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public (DatabasePartitionBase Partition, LevelWorldReport Report) Build(string p_Bundle, IReadOnlyList<LevelPlacement> p_Placements)
    {
        var s_PartitionGuid = Derive(p_Bundle + "/world");
        var s_Partition = new DatabasePartition { Name = p_Bundle + "/World", PartitionGuid = s_PartitionGuid };
        var s_Parts = new List<Guid>();
        var s_Objects = new Dictionary<string, Guid>();
        WorldPartData? s_Part = null;

        for (var i = 0; i < p_Placements.Count; i++)
        {
            var s_Placement = p_Placements[i];
            var s_Field = $"world.placements[{i}]";
            if (string.IsNullOrWhiteSpace(s_Placement.Id) || s_Objects.ContainsKey(s_Placement.Id))
                throw new BuildException(BuildError.InvalidInput, "A placement has no identifier or the identifier of another.", Field: s_Field);

            if (s_Part == null || s_Part.Objects.Count >= c_ObjectsPerPart)
            {
                var s_PartGuid = Derive(p_Bundle + "/world part/" + s_Parts.Count);
                if (s_Parts.Count == 0)
                    s_Partition.PrimaryInstanceGuid = s_PartGuid;
                s_Parts.Add(new Guid(s_PartGuid.Id));
                s_Part = new WorldPartData { Name = p_Bundle + "/World" + s_Parts.Count, Enabled = true };
                s_Partition.InstanceMap.Add(s_PartGuid, s_Part);
            }

            var s_ObjectGuid = Derive(p_Bundle + "/object/" + s_Placement.Id);
            s_Partition.InstanceMap.Add(s_ObjectGuid, Placement(s_Placement, s_Field));
            s_Part.Objects.Add(new CtrRef<GameObjectData>(s_PartitionGuid, s_ObjectGuid));
            s_Objects.Add(s_Placement.Id, new Guid(s_ObjectGuid.Id));
        }

        return (s_Partition, new LevelWorldReport(new Guid(s_PartitionGuid.Id), s_Parts, s_Objects));
    }

    static ReferenceObjectData Placement(LevelPlacement p_Placement, string p_Field)
    {
        var s_Blueprint = p_Placement.Blueprint;
        if (!Guid.TryParse(s_Blueprint?.Partition, out var s_BlueprintPartition) || !Guid.TryParse(s_Blueprint.Instance, out var s_BlueprintInstance))
            throw new BuildException(BuildError.InvalidInput, "A placement names no blueprint.", Field: p_Field + ".blueprint");

        if (p_Placement.Transform is not { Length: 12 } s_Transform)
            throw new BuildException(BuildError.InvalidInput, "A placement's transform is not 12 numbers.", Field: p_Field + ".transform");

        var s_Effect = s_Blueprint.Type == "EffectBlueprint";
        var s_Object = s_Effect ? new EffectReferenceObjectData { AutoStart = true } : new ReferenceObjectData();
        s_Object.IsEventConnectionTarget = (sbyte)Realm.Realm_None;
        s_Object.IsPropertyConnectionTarget = (sbyte)Realm.Realm_None;
        s_Object.BlueprintTransform = new LinearTransform
        {
            right = Vec(s_Transform, 0),
            up = Vec(s_Transform, 3),
            forward = Vec(s_Transform, 6),
            trans = Vec(s_Transform, 9)
        };
        s_Object.Blueprint = new CtrRef<fb.Blueprint>(Reference(s_BlueprintPartition), Reference(s_BlueprintInstance));
        s_Object.CastSunShadowEnable = true;
        s_Object.Excluded = p_Placement.Excluded;
        return s_Object;
    }

    static Vec3 Vec(double[] p_Values, int p_Start) =>
        new() { x = (float)p_Values[p_Start], y = (float)p_Values[p_Start + 1], z = (float)p_Values[p_Start + 2] };

    // GUID(Guid) clears the lowest bit of the last byte, which an existing game object's identifier can have set.
    static GUID Reference(Guid p_Guid) => new(p_Guid.ToString("D"));

    /// <summary>MapEditor's EbxEdits.DeriveGuid: four hashes of the seed, formatted as a name-based guid.</summary>
    static GUID Derive(string p_Seed)
    {
        var s_A = Hash(p_Seed, 5381);
        var s_B = Hash(p_Seed + "|b", 2166136261);
        var s_C = Hash(p_Seed + "|c", 16777619);
        var s_D = Hash(p_Seed + "|d", 1315423911);

        return new GUID($"{s_A:X8}-{(s_B >> 16) & 0xFFFF:X4}-5{s_B & 0x0FFF:X3}-{((s_C >> 16) & 0x3FFF) | 0x8000:X4}-{s_C & 0xFFFF:X4}{s_D:X8}");
    }

    static uint Hash(string p_Text, uint p_Seed)
    {
        var s_Hash = p_Seed;
        foreach (var s_Byte in Encoding.UTF8.GetBytes(p_Text))
            s_Hash = unchecked(s_Hash * 33) ^ s_Byte;

        // murmur3's finalizer.
        s_Hash = unchecked((s_Hash ^ (s_Hash >> 16)) * 0x85EBCA6B);
        s_Hash = unchecked((s_Hash ^ (s_Hash >> 13)) * 0xC2B2AE35);
        return s_Hash ^ (s_Hash >> 16);
    }
}
