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
	/// RaceVehicleReference, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IRaceVehicleReference :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of RaceVehicleReference.VehicleBundleHash, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBundleIdHash: 'BundleIdHash' from Excalibur, Genesis, Roboto.<br/>
		/// IBundleHash: 'BundleHash' from Jupiter.<br/>
		/// </remarks>
		public union VehicleBundleHashUnion(IBundleIdHash, IBundleHash);

		/// <remarks>
		/// VehicleInfo: 'RaceVehicleInfo' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, none in Genesis, Jupiter, Roboto.<br/>
		/// Default: { RichPresenceContext: 0, RideHeight: 0.0, TorqueSplit: 0.0 } in Excalibur, { RaceVehicleLongNameId: "", RaceVehicleMediumNameId: "", RaceVehicleShortNameId: "", TeamId: 0, MaxUpgradeLevels: { EngineUpgradeLevel: 0, TransmissionUpgradeLevel: 0, SteeringUpgradeLevel: 0, ChassisUpgradeLevel: 0, ImpactProtectionUpgradeLevel: 0 }, VehicleBaseHeat: 0, RideHeight: 0.0, RichPresenceContext: 0 } in Genesis, { VehicleName: "", RaceVehicleNameId: "", TeamId: 0, MaxUpgradeLevels: { EngineUpgradeLevel: 0, TransmissionUpgradeLevel: 0, SteeringUpgradeLevel: 0, ChassisUpgradeLevel: 0, ImpactProtectionUpgradeLevel: 0 }, VehicleBaseHeat: 0, RideHeight: 0.0, RichPresenceContext: 0 } in Jupiter, { MaxUpgradeLevels: { DriftUpgrade: 0.0, OnroadUpgrade: 0.0, OffroadUpgrade: 0.0, FightUpgrade: 0.0, GripUpgrade: 0.0, DragUpgrade: 0.0, PerformanceUpgrade: 0.0 }, RaceVehicleMediumNameId: "", RichPresenceContext: 0, RaceVehicleShortNameId: "", RideHeight: 0.0, RaceVehicleLongNameId: "" } in Roboto.<br/>
		/// </remarks>
		IRaceVehicleInfo VehicleInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleBundleHash: 'BundleIdHash' in Excalibur, Genesis, Roboto, 'BundleHash' in Jupiter.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Hash: 0 } in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		VehicleBundleHashUnion VehicleBundleHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BundleId: 'UInt32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		uint BundleId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BundleReference: 'BlueprintBundleReference' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Genesis, Jupiter, Roboto.<br/>
		/// Default: { Name: "", Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true }, BundleSettingsInfo: { GroupIdentifier: 0, GroupName: "" } }, Parents: null, ContainsControllable: false } in Genesis, { Name: "", Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true } }, BaseBundleHash: 0 } in Jupiter, { Parents: null, Settings: { Heap: { InitialSize: 0, HeapType: -644799530, AllowGrow: true }, BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, DynamicBundle: false }, Name: "", ContainsControllable: false } in Roboto.<br/>
		/// </remarks>
		IBlueprintBundleReference BundleReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HiQualityAudioBundleReference: 'BlueprintBundleReference' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// Default: { Name: "", Settings: { Heap: { HeapType: 3, InitialSize: 0, AllowGrow: true } }, BaseBundleHash: 0 } in Jupiter.<br/>
		/// </remarks>
		IBlueprintBundleReference HiQualityAudioBundleReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HiQualityAudioBundleHash: 'UInt32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 0 in Jupiter.<br/>
		/// </remarks>
		uint HiQualityAudioBundleHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
