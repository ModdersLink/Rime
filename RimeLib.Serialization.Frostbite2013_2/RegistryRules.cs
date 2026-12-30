using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Shared;

namespace RimeLib.Serialization.Frostbite2013_2;

/// <summary>
/// Frostbite 2013.2 registry rules, as measured on retail levels with analyze_registry and
/// derive_registry. Every bundle has one list, the NetworkRegistryAsset of its
/// <c>_networkregistry_win32</c> partition, and it covers the networked content that bundle ships,
/// reached by the level or not; content of other bundles is in their registries. Bit 0 of
/// <c>DataBusData.Flags</c> is what Frostbite 2 calls <c>NeedNetworkId</c>. Unlike Frostbite 2,
/// object variations and event syncs are not listed.
/// </summary>
public class RegistryRules : IRegistryRules, IGameInterface
{
    private IContainerTypeResolver m_Types = GameTypes.Default(EngineType.Frostbite2013_2);

    public void UseGame(Assembly p_Types) => m_Types = GameTypes.In(p_Types);

    public Assembly UsedTypes => m_Types.GetType("DataContainer").Assembly;

    private const string c_Registry = "NetworkRegistryAsset";
    private const ushort c_NeedNetworkId = 1;

    public bool CoversBundle => true;

    public bool OmitsEmptyRegistry => true;

    public EngineType[] GetSupportedEngines()
    {
        return new[] { EngineType.Frostbite2013_2 };
    }

    public IEnumerable<(string Kind, CtrRefBase Entry)> GetEntries(IReadOnlyList<DataContainerBase> p_Closure, Func<CtrRefBase, DataContainerBase?> p_Resolve)
    {
        foreach (var s_Instance in p_Closure)
        {
            if (s_Instance.Partition != null && IsListed(s_Instance, p_Resolve))
                yield return (c_Registry, Self(s_Instance));
        }
    }

    public IEnumerable<string> GetSubWorldBundles(DataContainerBase p_Instance)
    {
        if (p_Instance is ISubWorldReferenceObjectData s_SubWorld && !string.IsNullOrEmpty(s_SubWorld.BundleName))
            yield return s_SubWorld.BundleName;
    }

    public DataContainerBase CreateRegistry(IReadOnlyDictionary<string, List<CtrRefBase>> p_Entries)
    {
        var s_Registry = m_Types.Create<INetworkRegistryAsset>();
        foreach (var s_Entry in p_Entries.GetValueOrDefault(c_Registry) ?? new List<CtrRefBase>())
            s_Registry.Objects.Add(new SharedRef<IDataContainer>(s_Entry));

        var s_Instance = (DataContainerBase)s_Registry;
        s_Instance.InstanceId = new DataContainerId.Guid(GUID.Empty);
        return s_Instance;
    }

    public string GetRegistryPartitionName(string p_LevelPartition) => $"{p_LevelPartition}_networkregistry_win32";

    public void SetRegistry(DatabasePartitionBase p_Partition, IReadOnlyDictionary<string, List<CtrRefBase>> p_Entries)
    {
        var s_Registry = (INetworkRegistryAsset)p_Partition.PrimaryInstance;
        s_Registry.Objects.Clear();
        foreach (var s_Entry in p_Entries.GetValueOrDefault(c_Registry) ?? new List<CtrRefBase>())
            s_Registry.Objects.Add(new SharedRef<IDataContainer>(s_Entry));
    }

    public bool IsDescriptionOnly(DataContainerBase p_Instance)
    {
        return p_Instance is IInterfaceDescriptorData or IDynamicDataContainer;
    }

    public IEnumerable<string> GetLevelBundles(string p_LevelPartition)
    {
        yield return $"win32/{p_LevelPartition}";
    }

    private static bool IsListed(DataContainerBase p_Instance, Func<CtrRefBase, DataContainerBase?> p_Resolve)
    {
        switch (p_Instance)
        {
            case ISubWorldData:
                return false;
            case IBlueprint s_Blueprint:
                return NeedsNetworkId(s_Blueprint);
            case ISubWorldReferenceObjectData s_SubWorld:
                // A sub-world by bundle name; the one without a bundle (a blueprint instead) is not.
                return !string.IsNullOrEmpty(s_SubWorld.BundleName);
            case ISpawnReferenceObjectData:
                return true;
            case IReferenceObjectData s_Reference:
                return p_Resolve((CtrRefBase)s_Reference.Blueprint) is IBlueprint s_Target && NeedsNetworkId(s_Target) && s_Target is not ILevelData;
            case IUnlockAssetBase or ICharacterCustomizationAsset:
                return true;
            default:
                return IsNetworkedEntity(p_Instance);
        }
    }

    private static bool NeedsNetworkId(IBlueprint p_Blueprint) => (p_Blueprint.Flags & c_NeedNetworkId) != 0;

    // The types every one of the game's 1,254 registries lists whenever they occur (learned from the shipped data:
    // every registry that holds one of them), by name - several are their own classes, not the base types below
    // (BFObjectiveEntityData is no ObjectiveEntityData).
    private static readonly HashSet<string> s_AlwaysNetworked = new()
    {
        "BFObjectiveEntityData", "BangerEntityData", "CapturePointEntityData", "ChainlinkManagerEntityData", "CombatAreaTriggerEntityData",
        "CommanderEntityData", "DynamicFireEntityData", "DynamicWeaponPickupEntityData", "EliminationPreRoundEntityData", "ExplosionPackEntityData",
        "FlagCounterEntityData", "GameInteractionEntityData", "GetPlayerNameEntityData", "GrenadeEntityData", "GunMasterKillCounterEntityData",
        "KillCounterEntityData", "KitPickupEntityData", "LifeCounterEntityData", "MapMarkerEntityData", "MissileEntityData", "ObjectiveEntityData",
        "PickupEntityData", "PlayAnimationData", "PreRoundEntityData", "RailRideHeliData", "RoundOverEntityData", "SoldierEntityData",
        "SupplySphereEntityData", "SyncedBoolEntityData", "SyncedFloatEntityData", "SyncedIntEntityData", "SyncedSequenceEntityData",
        "SyncedStringEntityData", "SyncedTransformEntityData", "TicketCounterEntityData", "TrackPlayerEntityData", "TripwireEntityData",
        "VegetationTreeEntityData", "VehicleEntityData", "VehicleProjectileEntityData", "WeaponUnlockPickupEntityData",
    };

    private static bool IsNetworkedEntity(DataContainerBase p_Instance)
    {
        if (s_AlwaysNetworked.Contains(p_Instance.GetType().Name))
            return true;
        return p_Instance switch
        {
            IDebrisClusterData s_Debris => !s_Debris.ClientSideOnly,
            IBulletEntityData => false,
            IWeaponEntityData or IControllableEntityData or IProjectileEntityData
                or IVehicleProjectileEntityData or IPickupEntityData or IBangerEntityData
                or IVegetationBaseEntityData
                or ISyncedBoolEntityData or ISyncedIntEntityData or ISyncedFloatEntityData
                or ISyncedSequenceEntityData or ISyncedTransformEntityData
                or IObjectiveEntityData or ICapturePointEntityData or IMapMarkerEntityData
                or ICombatAreaTriggerEntityData or IGameInteractionEntityData
                or ILifeCounterEntityData or ITicketCounterEntityData or IKillCounterEntityData or IGetPlayerNameEntityData
                or IPreRoundEntityData or IRoundOverEntityData or ICoopLobbyEntityData
                or ITrackPlayerEntityData or ICommanderEntityData or IPlayAnimationData => true,
            _ => false,
        };
    }

    private static CtrRefBase Self(DataContainerBase p_Instance) => new(p_Instance.Partition!.PartitionGuid, p_Instance.InstanceId);
}
