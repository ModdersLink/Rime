using System.Text;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;
using RimeLib.Serialization.Frostbite2_0;
using RimeLib.Serialization.Frostbite2_0.Ebx;
using RimeLib.Serialization.Shared;
using RimeLib.Toolkit.Authoring;

namespace RimeLib.Toolkit.Frostbite2_0.Authoring;

/// <summary>
/// The project's placed objects as ReferenceObjectData in WorldPartData of one partition, in placement order. The
/// identifiers are MapEditor's derived guids of its seeds, so a rebuilt project keeps them.
/// </summary>
public class LevelWorld : ILevelWorld
{
    private static readonly IContainerTypeResolver s_Types = GameTypes.Default(EngineType.Frostbite2_0);

    // The engine's entity registration chokes on one huge part.
    const int c_ObjectsPerPart = 250;

    public EngineType[] GetSupportedEngines() => [EngineType.Frostbite2_0];

    public (DatabasePartitionBase Partition, LevelWorldReport Report) Build(string p_Bundle, IReadOnlyList<LevelPlacement> p_Placements, Func<uint, DatabasePartitionBase> p_Variation)
    {
        var s_PartitionGuid = Derive(p_Bundle + "/world");
        var s_Partition = new DatabasePartition { Name = p_Bundle + "/World", PartitionGuid = s_PartitionGuid };
        var s_Parts = new List<Guid>();
        var s_Objects = new Dictionary<string, Guid>();
        IWorldPartData? s_Part = null;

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
                s_Part = s_Types.CreateEmpty<IWorldPartData>(p_New => { ((DataContainerBase)p_New).InstanceId = new DataContainerId.Guid(s_PartGuid); p_New.Name = p_Bundle + "/World" + s_Parts.Count; p_New.Enabled = true; });
                s_Partition.AddInstance((DataContainerBase)s_Part);
            }

            var s_ObjectGuid = Derive(p_Bundle + "/object/" + s_Placement.Id);
            var s_Object = Placement(s_Placement, s_Field);
            if (s_Placement.Blueprint?.Type is "SpatialPrefabBlueprint" or "VehicleBlueprint")
                s_Part.NeedNetworkId = true;

            ((DataContainerBase)s_Object).InstanceId = new DataContainerId.Guid(s_ObjectGuid);
            if (s_Placement.Variation != 0)
                s_Object.ObjectVariation = Reference(p_Variation(s_Placement.Variation));

            s_Partition.AddInstance((DataContainerBase)s_Object);
            s_Part.Objects.Add(new SharedRef<IGameObjectData>(s_PartitionGuid, new DataContainerId.Guid(s_ObjectGuid)));
            s_Objects.Add(s_Placement.Id, new Guid(s_ObjectGuid.Id));
        }

        return (s_Partition, new LevelWorldReport(new Guid(s_PartitionGuid.Id), s_Parts, s_Objects));
    }

    public DatabasePartitionBase ObjectRoot(string p_Name, IEnumerable<(DatabasePartitionBase Blueprint, DatabasePartitionBase? Variation)> p_Objects)
    {
        var s_Partition = new DatabasePartition { Name = p_Name, PartitionGuid = Derive(p_Name), PrimaryInstanceGuid = Derive(p_Name + "/root") };
        var s_Root = s_Types.CreateEmpty<ISubWorldData>(p_New => { ((DataContainerBase)p_New).InstanceId = new DataContainerId.Guid(s_Partition.PrimaryInstanceGuid); p_New.Name = p_Name; });
        s_Partition.AddInstance((DataContainerBase)s_Root);

        foreach (var (s_Blueprint, s_Variation) in p_Objects)
        {
            var s_Object = s_Types.CreateEmpty<IReferenceObjectData>(p_New =>
            {
                ((DataContainerBase)p_New).InstanceId = new DataContainerId.Guid(Derive(p_Name + "/" + s_Blueprint.Name + s_Variation?.Name));
                p_New.Blueprint = new SharedRef<IBlueprint>(s_Blueprint.PartitionGuid, s_Blueprint.PrimaryInstance.InstanceId);
                p_New.BlueprintTransform = LevelComposer.Identity();
            });
            if (s_Variation != null)
                s_Object.ObjectVariation = Reference(s_Variation);
            s_Root.Objects.Add(new SharedRef<IGameObjectData>(s_Partition.PartitionGuid, ((DataContainerBase)s_Object).InstanceId));
            s_Partition.AddInstance((DataContainerBase)s_Object);
        }

        return s_Partition;
    }

    static ICtrRef<IObjectVariation> Reference(DatabasePartitionBase p_Variation) => new SharedRef<IObjectVariation>(p_Variation.PartitionGuid, p_Variation.PrimaryInstance.InstanceId);

    static IReferenceObjectData Placement(LevelPlacement p_Placement, string p_Field)
    {
        var s_Blueprint = p_Placement.Blueprint;
        if (!Guid.TryParse(s_Blueprint?.Partition, out var s_BlueprintPartition) || !Guid.TryParse(s_Blueprint.Instance, out var s_BlueprintInstance))
            throw new BuildException(BuildError.InvalidInput, "A placement names no blueprint.", Field: p_Field + ".blueprint");

        if (p_Placement.Transform is not { Length: 12 } s_Transform)
            throw new BuildException(BuildError.InvalidInput, "A placement's transform is not 12 numbers.", Field: p_Field + ".transform");

        var s_Object = s_Blueprint.Type switch
        {
            "EffectBlueprint" => s_Types.CreateEmpty<IEffectReferenceObjectData>(p_New => p_New.AutoStart = true),
            "VehicleBlueprint" => VehicleSpawn(),
            _ => s_Types.CreateEmpty<IReferenceObjectData>(),
        };
        s_Object.IsEventConnectionTarget = (sbyte)Realm.Realm_None;
        s_Object.IsPropertyConnectionTarget = (sbyte)Realm.Realm_None;
        s_Object.BlueprintTransform = new LinearTransform
        {
            right = Vec(s_Transform, 0),
            up = Vec(s_Transform, 3),
            forward = Vec(s_Transform, 6),
            trans = Vec(s_Transform, 9)
        };
        s_Object.Blueprint = new SharedRef<IBlueprint>(AssetIds.Reference(s_BlueprintPartition), new DataContainerId.Guid(AssetIds.Reference(s_BlueprintInstance)));
        s_Object.CastSunShadowEnable = true;
        s_Object.Excluded = p_Placement.Excluded;
        return s_Object;
    }

    /// <summary>
    /// A vehicle that both teams can take, with the values of the stock levels' neutral vehicles. The client
    /// crashes on a vehicle that a plain ReferenceObjectData made.
    /// </summary>
    internal static IVehicleSpawnReferenceObjectData VehicleSpawn() => s_Types.CreateEmpty<IVehicleSpawnReferenceObjectData>(p_New =>
    {
        p_New.AirdropTransform = LevelComposer.Identity();
        p_New.AirDropCarrierTransform = LevelComposer.Identity();
        p_New.ControllableInput = LevelComposer.Identity();
        p_New.ControllableTransform = LevelComposer.Identity();
        p_New.Team = TeamId.TeamNeutral;
        p_New.Enabled = true;
        p_New.AutoSpawn = true;
        p_New.InitialAutoSpawn = true;
        p_New.SpawnDelay = 30;
        p_New.MaxCountSimultaneously = 1;
        p_New.SpawnAreaRadius = 2.5f;
        p_New.SpawnProtectionRadius = 20;
        p_New.SpawnProtectionFriendlyKilledTime = 30;
        p_New.SpawnProtectionCheckAllTeams = true;
        p_New.ClearBangersOnSpawn = true;
        p_New.TakeControlOnTransformChange = true;
        p_New.ReturnControlOnIdle = true;
        p_New.OnlySendEventForHumanPlayers = true;
        p_New.UseAsSpawnPoint = true;
        p_New.TimeUntilAbandoned = 10;
        p_New.TimeUntilAbandonedIsDestroyed = 10;
        p_New.BotBailOutDelay = 0.5f;
        p_New.RespawnRange = 15;
        p_New.KeepAliveRadius = 20;
        p_New.AffectedByImpulse = true;
    });

    static Vec3 Vec(double[] p_Values, int p_Start) =>
        new() { x = (float)p_Values[p_Start], y = (float)p_Values[p_Start + 1], z = (float)p_Values[p_Start + 2] };

    /// <summary>MapEditor's EbxEdits.DeriveGuid: four hashes of the seed, formatted as a name-based guid.</summary>
    internal static GUID Derive(string p_Seed)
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
