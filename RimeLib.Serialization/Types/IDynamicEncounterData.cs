///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// DynamicEncounterData, declared in Beyond, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Morrison.<br/>
	/// </remarks>
	public interface IDynamicEncounterData :
		IDataContainer
	{
		/// <remarks>
		/// BpBundleRef: 'BlueprintBundleReference' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// Default: { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { HeapType: -644799530, InitialSize: 0, AllowGrow: true } }, AutoLoadBundles: null, Name: "", Parents: null, ContainsControllable: false } in Beyond, { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { HeapType: -644799530, InitialSize: 0, AllowGrow: true } }, Name: "", AutoLoadBundles: null, ParentBlueprintBundleReference: null, Parents: null, ContainsControllable: false } in Glacier, { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { InitialSize: 0, HeapType: -644799530, AllowGrow: true } }, Parents: null, AutoLoadBundles: null, ParentBlueprintBundleReference: null, Name: "", ContainsControllable: false } in Morrison.<br/>
		/// </remarks>
		IBlueprintBundleReference BpBundleRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TemplateBundleRef: 'BlueprintBundleReference' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// Default: { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { HeapType: -644799530, InitialSize: 0, AllowGrow: true } }, AutoLoadBundles: null, Name: "", Parents: null, ContainsControllable: false } in Beyond, { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { HeapType: -644799530, InitialSize: 0, AllowGrow: true } }, Name: "", AutoLoadBundles: null, ParentBlueprintBundleReference: null, Parents: null, ContainsControllable: false } in Glacier, { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { InitialSize: 0, HeapType: -644799530, AllowGrow: true } }, Parents: null, AutoLoadBundles: null, ParentBlueprintBundleReference: null, Name: "", ContainsControllable: false } in Morrison.<br/>
		/// </remarks>
		IBlueprintBundleReference TemplateBundleRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnchorConditions: 'AnchorConditions[]' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IList<IAnchorConditions> AnchorConditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WorldAnchorSearchType: 'WorldAnchorSearchTypeBase' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IWorldAnchorSearchTypeBase? WorldAnchorSearchType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticTemplate: 'TemplateAsset' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		ITemplateAsset? StaticTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EncounterGroup: 'DynamicEncounterGroupData' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IDynamicEncounterGroupData? EncounterGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExtraSpawnData: 'DynamicContentExtraSpawnData[]' in Beyond, Glacier.<br/>
		/// Flags: none in Beyond, Glacier.<br/>
		/// </remarks>
		IList<IDynamicContentExtraSpawnData?> ExtraSpawnData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticBlueprint: 'Blueprint' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IBlueprint? StaticBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EncounterGuid: 'Guid' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		Guid EncounterGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DespawnDistance: 'Float32' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: -1.0 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		float DespawnDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rarity: 'DynamicEncounterRarity' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 0 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		DynamicEncounterRarity Rarity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CooldownTimer: 'Float32' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 0.0 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		float CooldownTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDistance: 'Float32' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: -1.0 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		float MaxDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnAngle: 'SpawnAngle' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 0 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		SpawnAngle SpawnAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinDistance: 'Float32' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 1.0 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		float MinDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersistenceTimeOut: 'Float32' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: -1.0 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		float PersistenceTimeOut
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClaimAnchorDuration: 'Float32' in Beyond, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: -1.0 in Beyond, Glacier.<br/>
		/// </remarks>
		float ClaimAnchorDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CooldownTriggersAfterDespawn: 'Boolean' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		bool CooldownTriggersAfterDespawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Persist: 'Boolean' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		bool Persist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequireImmediateSpawn: 'Boolean' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		bool RequireImmediateSpawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticBundling: 'Boolean' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		bool StaticBundling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideGroupSettings: 'Boolean' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		bool OverrideGroupSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClaimAnchor: 'Boolean' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		bool ClaimAnchor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnsOccupyLocations: 'Boolean' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Glacier, true in Morrison.<br/>
		/// </remarks>
		bool SpawnsOccupyLocations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersistenceTimeOutEnabledByDefault: 'Boolean' in Beyond, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Glacier.<br/>
		/// </remarks>
		bool PersistenceTimeOutEnabledByDefault
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseCameraForSpawnAngle: 'Boolean' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		bool UseCameraForSpawnAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x879ba664: 'Blueprint' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBlueprint? _field_0x879ba664
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbbc55e3d: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.5 in Glacier.<br/>
		/// </remarks>
		float _field_0xbbc55e3d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xadf8c581: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint _field_0xadf8c581
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseLineOfSightCheck: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool UseLineOfSightCheck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x23e904c4: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool _field_0x23e904c4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
