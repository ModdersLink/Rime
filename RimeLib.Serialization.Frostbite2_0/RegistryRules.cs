using System;
using System.Collections.Generic;
using System.Linq;
using Rime.Serialization.Types;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Conversion;
using RimeLib.Serialization.Shared;

namespace RimeLib.Serialization.Frostbite2_0;

/// <summary>
/// Frostbite 2 registry rules, as measured on retail levels with analyze_registry: networked entity
/// data, unlocks, variations and customizations, the skinned meshes unlocks point at, blueprints
/// that need a network id and the reference objects of such blueprints.
/// </summary>
public class RegistryRules : IRegistryRules
{
    private const string c_Entities = "RegistryContainer.EntityRegistry";
    private const string c_Assets = "RegistryContainer.AssetRegistry";
    private const string c_Blueprints = "RegistryContainer.BlueprintRegistry";
    private const string c_ReferenceObjects = "RegistryContainer.ReferenceObjectRegistry";

    public bool CoversBundle => false;

    public EngineType[] GetSupportedEngines()
    {
        return new[] { EngineType.Frostbite2_0 };
    }

    public IEnumerable<(string Kind, CtrRefBase Entry)> GetEntries(IReadOnlyList<DataContainerBase> p_Closure, Func<CtrRefBase, DataContainerBase?> p_Resolve)
    {
        var s_Listed = new HashSet<string>();
        foreach (var s_Instance in p_Closure)
        {
            foreach (var s_Entry in GetEntries(s_Instance, p_Resolve))
            {
                if (s_Entry.Kind is c_Entities or c_ReferenceObjects)
                    s_Listed.Add(Key(s_Entry.Entry));
                yield return s_Entry;
            }
        }

        // A prefab without a network id of its own (world parts above all) is listed when it holds a
        // listed object itself, or objects that are networked without being in a registry (test
        // soldiers), or when an event from outside starts one of its model animations (building
        // collapses; cloth animations started by the prefab itself don't count); and with it every reference object that places it. Listing a
        // reference object can list the prefab holding it, so this runs to a fixed point.
        var s_Prefabs = p_Closure.OfType<IPrefabBlueprint>().Where(p_P => !p_P.NeedNetworkId && ((DataContainerBase)p_P).Partition != null).ToList();
        var s_References = p_Closure.OfType<IReferenceObjectData>().Where(p_R => ((DataContainerBase)p_R).Partition != null && !s_Listed.Contains(Key(Self(p_R)))).ToList();
        var s_ListedPrefabs = new HashSet<string>();
        for (var s_Changed = true; s_Changed;)
        {
            s_Changed = false;
            foreach (var s_Prefab in s_Prefabs)
            {
                var s_Self = Self(s_Prefab);
                if (s_ListedPrefabs.Contains(Key(s_Self)) ||
                    !(s_Prefab.Objects.Any(p_O => s_Listed.Contains(Key((CtrRefBase)p_O)) || p_Resolve((CtrRefBase)p_O) is ISoldierTestEntityData) || StartsAnimationFromOutside(s_Prefab, p_Resolve)))
                    continue;

                s_ListedPrefabs.Add(Key(s_Self));
                s_Changed = true;
                yield return (c_Blueprints, s_Self);
            }

            foreach (var s_Reference in s_References)
            {
                var s_Self = Self(s_Reference);
                if (s_Listed.Contains(Key(s_Self)) || !s_ListedPrefabs.Contains(Key((CtrRefBase)s_Reference.Blueprint)))
                    continue;

                s_Listed.Add(Key(s_Self));
                s_Changed = true;
                yield return (c_ReferenceObjects, s_Self);
            }
        }
    }

    /// <summary>An event from the prefab's interface (from outside, e.g. destruction) starts a model animation.</summary>
    private static bool StartsAnimationFromOutside(IPrefabBlueprint p_Prefab, Func<CtrRefBase, DataContainerBase?> p_Resolve)
    {
        return !p_Prefab.Descriptor.IsNull() && p_Prefab.EventConnections.Any(p_C =>
            p_C.Source.InstanceId.Equals(p_Prefab.Descriptor.InstanceId) && p_Resolve((CtrRefBase)p_C.Target) is IModelAnimationEntityData);
    }

    private static CtrRefBase Self(object p_Instance)
    {
        var s_Instance = (DataContainerBase)p_Instance;
        return new CtrRefBase(s_Instance.Partition!.PartitionGuid, s_Instance.InstanceId);
    }

    private static string Key(CtrRefBase p_Ref) => $"{p_Ref.PartitionGuid}/{p_Ref.InstanceId}";

    private static IEnumerable<(string Kind, CtrRefBase Entry)> GetEntries(DataContainerBase p_Instance, Func<CtrRefBase, DataContainerBase?> p_Resolve)
    {
        if (p_Instance.Partition == null)
            yield break;

        var s_Self = new CtrRefBase(p_Instance.Partition.PartitionGuid, p_Instance.InstanceId);

        if (IsNetworkedEntity(p_Instance))
            yield return (c_Entities, s_Self);

        if (p_Instance is IUnlockAssetBase or IObjectVariation or ICharacterCustomizationAsset)
            yield return (c_Assets, s_Self);

        // Skinned meshes are listed only when an unlock points at them.
        if (p_Instance is IUnlockAsset s_Unlock)
        {
            foreach (var s_Linked in s_Unlock.LinkedTo.Cast<CtrRefBase>())
            {
                switch (p_Resolve(s_Linked))
                {
                    case ISkinnedMeshAsset:
                        yield return (c_Assets, s_Linked);
                        break;
                    case IBlueprintAndVariationPair s_Pair when p_Resolve((CtrRefBase)s_Pair.BaseAsset) is ISkinnedMeshAsset:
                        yield return (c_Assets, (CtrRefBase)s_Pair.BaseAsset);
                        break;
                }
            }
        }

        if (p_Instance is IBlueprint { NeedNetworkId: true })
            yield return (c_Blueprints, s_Self);

        // Spawn points and sub-world references have no blueprint of their own to ask; they are always
        // listed. The level's reference to itself (LevelData.LevelReference) is not.
        if (p_Instance is IReferenceObjectData s_Reference &&
            (p_Instance is ISpawnReferenceObjectData or ISubWorldReferenceObjectData ||
             p_Resolve((CtrRefBase)s_Reference.Blueprint) is IBlueprint { NeedNetworkId: true } and not ILevelData))
            yield return (c_ReferenceObjects, s_Self);
    }

    public IEnumerable<string> GetSubWorldBundles(DataContainerBase p_Instance) =>
        p_Instance is ISubWorldReferenceObjectData s_SubWorld && !string.IsNullOrEmpty(s_SubWorld.BundleName) ? [s_SubWorld.BundleName] : [];

    public DataContainerBase CreateRegistry(IReadOnlyDictionary<string, List<CtrRefBase>> p_Entries) =>
        CreateRegistry(GameTypes.Default(EngineType.Frostbite2_0), p_Entries);

    private static DataContainerBase CreateRegistry(IContainerTypeResolver p_Types, IReadOnlyDictionary<string, List<CtrRefBase>> p_Entries)
    {
        var s_Registry = p_Types.CreateEmpty<IRegistryContainer>();
        Fill(s_Registry.EntityRegistry, c_Entities);
        Fill(s_Registry.AssetRegistry, c_Assets);
        Fill(s_Registry.BlueprintRegistry, c_Blueprints);
        Fill(s_Registry.ReferenceObjectRegistry, c_ReferenceObjects);

        var s_Instance = (DataContainerBase)s_Registry;
        s_Instance.InstanceId = new DataContainerId.Guid(GUID.Empty);
        return s_Instance;

        void Fill(IList<ICtrRef<IDataContainer>> p_List, string p_Kind)
        {
            foreach (var s_Entry in p_Entries.GetValueOrDefault(p_Kind) ?? new List<CtrRefBase>())
                p_List.Add(new SharedRef<IDataContainer>(s_Entry));
        }
    }

    // The registry is embedded in the level partition.
    public string? GetRegistryPartitionName(string p_LevelPartition) => p_LevelPartition;

    /// <summary>Puts the entries into the level partition's RegistryContainer, adding one if it has none.</summary>
    public void SetRegistry(DatabasePartitionBase p_Partition, IReadOnlyDictionary<string, List<CtrRefBase>> p_Entries)
    {
        var s_Partition = (Ebx.DatabasePartition)p_Partition;
        if (s_Partition.PrimaryInstance is not ISubWorldData s_Level)
            throw new ArgumentException($"'{p_Partition.Name}' is not a level partition.", nameof(p_Partition));

        var s_Registry = CreateRegistry(GameTypes.Of(s_Level), p_Entries);
        var s_Guid = s_Level.RegistryContainer is ICtrRef<IRegistryContainer> { InstanceId: DataContainerId.Guid s_Existing } && s_Partition.InstanceMap.ContainsKey(s_Existing)
            ? s_Existing.Id
            : PartitionConversion.Derived(s_Partition.PartitionGuid, "registry");

        s_Registry.InstanceId = new DataContainerId.Guid(s_Guid);
        s_Registry.Partition = s_Partition;
        s_Partition.InstanceMap[s_Registry.InstanceId] = s_Registry;
        s_Level.RegistryContainer = new SharedRef<IRegistryContainer>(s_Partition.PartitionGuid, s_Registry.InstanceId);
    }

    public bool IsDescriptionOnly(DataContainerBase p_Instance)
    {
        return p_Instance is IInterfaceDescriptorData;
    }

    public IEnumerable<string> GetLevelBundles(string p_LevelPartition)
    {
        yield return $"win32/{p_LevelPartition}";
        yield return $"win32/{p_LevelPartition}_settings_win32";
    }

    private static bool IsNetworkedEntity(DataContainerBase p_Instance)
    {
        return p_Instance switch
        {
            IDebrisClusterData s_Debris => !s_Debris.ClientSideOnly,
            IBulletEntityData => false,
            IWeaponEntityData or IControllableEntityData or IProjectileEntityData or IVehicleProjectileEntityData
                or IPickupEntityData or IBangerEntityData or IVegetationBaseEntityData
                or ISyncedBoolEntityData or ISyncedSequenceEntityData or ISyncedTransformEntityData or IEventSyncEntityData
                or ICoopLobbyEntityData
                or IObjectiveEntityData or ICapturePointEntityData or IMapMarkerEntityData or ICombatAreaTriggerEntityData
                or IGameInteractionEntityData or ILifeCounterEntityData or ITicketCounterEntityData or IKillCounterEntityData
                or IGunMasterKillCounterEntityData or IFlagCounterEntityData or ITrackPlayerEntityData or IAmmoCrateEntityData
                or IPreRoundEntityData or IRoundOverEntityData => true,
            _ => false,
        };
    }
}
