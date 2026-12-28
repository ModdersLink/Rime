using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Rime.Serialization.Types;
using Newtonsoft.Json;
using RimeLib.Frostbite;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization.Conversion;
using RimeLib.Serialization.Shared;

namespace RimeLib.Serialization.Frostbite2_0;

/// <summary>Frostbite 2 registry containers (fb::RegistryContainer) and the SubWorldData that carries one.</summary>
public class RegistryContainerBuilder : IRegistryContainerBuilder
{
    public EngineType[] GetSupportedEngines() => new[] { EngineType.Frostbite2_0 };

    public DataContainerBase Create()
    {
        var s_Registry = (DataContainerBase)GameTypes.Default(EngineType.Frostbite2_0).CreateEmpty<IRegistryContainer>();
        s_Registry.InstanceId = new DataContainerId.Guid(GUID.Empty);
        return s_Registry;
    }

    public void Add(DataContainerBase p_Registry, DatabasePartitionBase p_Partition)
    {
        var s_Registry = (IRegistryContainer)p_Registry;

        foreach (var s_Instance in p_Partition.Instances)
        {
            if (s_Instance is not IDataContainer s_DataContainer)
                continue;

            if (s_DataContainer is IBlueprint s_Blueprint && s_Blueprint.NeedNetworkId)
                Insert(s_Registry.BlueprintRegistry, p_Partition.PartitionGuid, ((DataContainerBase)s_Blueprint).InstanceId);

            if (s_DataContainer is IBangerEntityData ||
                s_DataContainer is ICapturePointEntityData ||
                s_DataContainer is ICombatAreaTriggerEntityData ||
                s_DataContainer is IControllableEntityData ||
                (s_DataContainer is IDebrisClusterData s_DebrisClusterData && s_DebrisClusterData.ClientSideOnly == false) ||
                s_DataContainer is IGameInteractionEntityData ||
                s_DataContainer is IMapMarkerEntityData ||
                s_DataContainer is IPickupEntityData ||
                s_DataContainer is IPreRoundEntityData ||
                (s_DataContainer is IProjectileEntityData && s_DataContainer is not IBulletEntityData) ||
                s_DataContainer is IRoundOverEntityData ||
                s_DataContainer is ISyncedBoolEntityData ||
                s_DataContainer is ISyncedFloatEntityData ||
                s_DataContainer is ISyncedIntEntityData ||
                s_DataContainer is ISyncedSequenceEntityData ||
                s_DataContainer is ISyncedTransformEntityData ||
                s_DataContainer is ITicketCounterEntityData ||
                s_DataContainer is IVegetationBaseEntityData ||
                s_DataContainer is IVehicleProjectileEntityData ||
                s_DataContainer is IWeaponEntityData)
            {
                Insert(s_Registry.EntityRegistry, p_Partition.PartitionGuid, ((DataContainerBase)s_DataContainer).InstanceId);
            }

            if (s_DataContainer is IUnlockAssetBase || s_DataContainer is ICharacterCustomizationAsset)
                Insert(s_Registry.AssetRegistry, p_Partition.PartitionGuid, ((DataContainerBase)s_DataContainer).InstanceId);

            // A SubWorld's registry has to carry the MeshVariationDatabase so
            // Level:RegisterEntityResources feeds it into the mesh-variation index at load. A
            // prepended MVDB binds at runtime but never reaches that index.
            if (s_DataContainer is IMeshVariationDatabase)
                Insert(s_Registry.AssetRegistry, p_Partition.PartitionGuid, ((DataContainerBase)s_DataContainer).InstanceId);

            // A vehicle's interior HUD, screens and FLIR come from the UI assets and the HUD
            // LogicPrefabBlueprint. On a map that has no such vehicle these load but nothing
            // activates them unless the registry carries them. Matching on TypeName avoids naming
            // every concrete UI class. LogicPrefabBlueprint has NeedNetworkId false, so the
            // BlueprintRegistry rule above skips it.
            var s_TypeName = s_DataContainer.GetType().Name;
            var s_IsUiAsset = s_TypeName.StartsWith("UI", StringComparison.Ordinal)
                && (s_TypeName.EndsWith("Asset", StringComparison.Ordinal) || s_TypeName.EndsWith("CompData", StringComparison.Ordinal));
            if (s_IsUiAsset || s_DataContainer is ILogicPrefabBlueprint)
                Insert(s_Registry.AssetRegistry, p_Partition.PartitionGuid, ((DataContainerBase)s_DataContainer).InstanceId);

            if (s_DataContainer is IUnlockAsset s_Unlock)
                InsertUnlockAssets(s_Registry, s_Unlock);

            if (s_DataContainer is ICustomizeSoldierData s_CustomizeSoldierData)
            {
                foreach (var s_Visual in s_CustomizeSoldierData.VisualGroups)
                {
                    foreach (var s_UnlockRef in s_Visual.Visual)
                    {
                        var s_VisualUnlock = s_UnlockRef.Get();
                        if (s_VisualUnlock != null)
                            InsertUnlockAssets(s_Registry, s_VisualUnlock);
                    }
                }
            }

            if (s_DataContainer is IReferenceObjectData s_RefObject)
            {
                var s_BlueprintObj = s_RefObject.Blueprint.Get();
                if ((s_BlueprintObj == null && s_RefObject.GetType().Name != "ReferenceObjectData") || (s_BlueprintObj != null && s_BlueprintObj.NeedNetworkId && s_BlueprintObj is not ILevelData))
                    Insert(s_Registry.ReferenceObjectRegistry, p_Partition.PartitionGuid, ((DataContainerBase)s_RefObject).InstanceId);

                InsertIfResolved(s_Registry.AssetRegistry, s_RefObject.ObjectVariation);
            }

            if (s_DataContainer is IObjectVariationSwitchEntityData s_ObjectVariationSwitchEntityData)
            {
                InsertIfResolved(s_Registry.AssetRegistry, s_ObjectVariationSwitchEntityData.Variation1);
                InsertIfResolved(s_Registry.AssetRegistry, s_ObjectVariationSwitchEntityData.Variation2);
            }
        }
    }

    private static void InsertUnlockAssets(IRegistryContainer p_Registry, IUnlockAsset p_Unlock)
    {
        foreach (var s_AssetRef in p_Unlock.LinkedTo)
        {
            var s_Asset = s_AssetRef.Get();
            if (s_Asset == null)
                continue;

            if (s_Asset is IObjectVariation || s_Asset is ISkinnedMeshAsset)
                Insert(p_Registry.AssetRegistry, s_AssetRef.PartitionGuid, s_AssetRef.InstanceId);

            if (s_Asset is IBlueprintAndVariationPair s_Pair)
            {
                InsertIfResolved(p_Registry.AssetRegistry, s_Pair.Variation);

                if (s_Pair.BaseAsset.Get() is ISkinnedMeshAsset)
                    Insert(p_Registry.AssetRegistry, s_Pair.BaseAsset.PartitionGuid, s_Pair.BaseAsset.InstanceId);
            }
        }
    }

    private static void InsertIfResolved(IList<ICtrRef<IDataContainer>> p_Registry, ICtrRef<IObjectVariation> p_Ref)
    {
        if (p_Ref.Get() != null)
            Insert(p_Registry, p_Ref.PartitionGuid, p_Ref.InstanceId);
    }

    private static void Insert(IList<ICtrRef<IDataContainer>> p_Registry, GUID p_Partition, DataContainerId p_Instance)
    {
        var s_Guid = (DataContainerId.Guid)p_Instance;
        if (p_Registry.Any(x => x.InstanceId == s_Guid))
            return;

        p_Registry.Add(new SharedRef<IDataContainer>(p_Partition, new DataContainerId.Guid(s_Guid.Id)));
    }

    public RegistryContainerModel? Read(DataContainerBase p_Instance)
    {
        if (p_Instance is not IRegistryContainer s_Registry)
            return null;

        var s_Model = new RegistryContainerModel();
        s_Model.Entities.AddRange(s_Registry.EntityRegistry.Cast<CtrRefBase>());
        s_Model.Assets.AddRange(s_Registry.AssetRegistry.Cast<CtrRefBase>());
        s_Model.Blueprints.AddRange(s_Registry.BlueprintRegistry.Cast<CtrRefBase>());
        s_Model.ReferenceObjects.AddRange(s_Registry.ReferenceObjectRegistry.Cast<CtrRefBase>());
        return s_Model;
    }

    public DatabasePartitionBase CreateSubWorld(string p_PartitionName, string p_SubWorldName, RegistryContainerModel p_Registry)
    {
        // The loader resolves the SubWorld by name, so these guids are internal only, but they still
        // have to be unique across the level's loaded partitions or two sidecars collide.
        var s_PartGuid = PartitionConversion.Derived(new GUID(Guid.Empty), p_PartitionName.ToLowerInvariant());
        var s_SubWorldGuid = PartitionConversion.Derived(s_PartGuid, "subworld");
        var s_DescriptorGuid = PartitionConversion.Derived(s_PartGuid, "descriptor");
        var s_RegistryGuid = PartitionConversion.Derived(s_PartGuid, "registry");

        var s_Entities = Refs(p_Registry.Entities);
        var s_Assets = Refs(p_Registry.Assets);
        var s_Blueprints = Refs(p_Registry.Blueprints);
        var s_RefObjects = Refs(p_Registry.ReferenceObjects);

        var s_SubWorld = new Dictionary<string, object?>
        {
            ["$type"] = "SubWorldData",
            ["Name"] = p_SubWorldName,
            ["PropertyConnections"] = Array.Empty<object>(),
            ["LinkConnections"] = Array.Empty<object>(),
            ["EventConnections"] = Array.Empty<object>(),
            ["Descriptor"] = MakeRef(s_PartGuid, s_DescriptorGuid),
            ["NeedNetworkId"] = false,
            ["InterfaceHasConnections"] = false,
            ["AlwaysCreateEntityBusClient"] = false,
            ["AlwaysCreateEntityBusServer"] = false,
            ["Objects"] = Array.Empty<object>(),
            ["RegistryContainer"] = MakeRef(s_PartGuid, s_RegistryGuid),
            ["IsWin32SubLevel"] = true,
            ["IsXenonSubLevel"] = true,
            ["IsPs3SubLevel"] = true,
            ["RememberStateOnStreamOut"] = false,
        };

        var s_Descriptor = new Dictionary<string, object?>
        {
            ["$type"] = "InterfaceDescriptorData",
            ["Fields"] = Array.Empty<object>(),
            ["InputEvents"] = Array.Empty<object>(),
            ["OutputEvents"] = Array.Empty<object>(),
            ["InputLinks"] = Array.Empty<object>(),
            ["OutputLinks"] = Array.Empty<object>(),
        };

        var s_RegistryContainer = new Dictionary<string, object?>
        {
            ["$type"] = "RegistryContainer",
            ["EntityRegistry"] = s_Entities,
            ["AssetRegistry"] = s_Assets,
            ["BlueprintRegistry"] = s_Blueprints,
            ["ReferenceObjectRegistry"] = s_RefObjects,
        };

        var s_Json = JsonConvert.SerializeObject(new
        {
            PartitionGuid = s_PartGuid.ToString(),
            PrimaryInstanceGuid = s_SubWorldGuid.ToString(),
            Name = p_PartitionName,
            Instances = new Dictionary<string, object?>
            {
                [s_SubWorldGuid.ToString()] = s_SubWorld,
                [s_DescriptorGuid.ToString()] = s_Descriptor,
                [s_RegistryGuid.ToString()] = s_RegistryContainer,
            },
        }, Formatting.Indented);

        using var s_JsonReader = new StringReader(s_Json);
        return new PartitionConverter().FromJsonStream(s_JsonReader);
    }

    private static object MakeRef(GUID p_Partition, GUID p_Instance) => new
    {
        PartitionGuid = p_Partition.ToString(),
        InstanceGuid = p_Instance.ToString(),
    };

    private static List<object> Refs(IEnumerable<CtrRefBase> p_Refs) =>
        p_Refs.Where(p_R => p_R.InstanceId is DataContainerId.Guid)
            .Select(p_R => MakeRef(p_R.PartitionGuid, ((DataContainerId.Guid)p_R.InstanceId).Id)).ToList();
}
