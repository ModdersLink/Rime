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
	/// VehicleSpawnParameters, declared in Genesis, Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Genesis, Jupiter.<br/>
	/// </remarks>
	public interface IVehicleSpawnParameters
	{
		/// <summary>
		/// The type of VehicleSpawnParameters.Vehicle, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBundleIdHash: 'BundleIdHash' from Genesis.<br/>
		/// IBundleHash: 'BundleHash' from Jupiter.<br/>
		/// </remarks>
		public union VehicleUnion(IBundleIdHash, IBundleHash);

		/// <remarks>
		/// VehicleItemId: 'ItemId' in Genesis.<br/>
		/// Flags: Blittable in Genesis.<br/>
		/// Default: { Id: 0 } in Genesis.<br/>
		/// </remarks>
		IItemId VehicleItemId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Vehicle: 'BundleIdHash' in Genesis, 'BundleHash' in Jupiter.<br/>
		/// Flags: Blittable in Genesis, Jupiter.<br/>
		/// Default: { Hash: 0 } in Genesis, Jupiter.<br/>
		/// </remarks>
		VehicleUnion Vehicle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSpeed: 'Float32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0.0 in Genesis.<br/>
		/// </remarks>
		float MaxSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnSpeed: 'Float32' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: 0.0 in Genesis, Jupiter.<br/>
		/// </remarks>
		float SpawnSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpgradeSettings: 'RaceVehicleUpgradeSettings' in Genesis, Jupiter.<br/>
		/// Flags: Blittable in Genesis, Jupiter.<br/>
		/// Default: { EngineUpgradeLevel: 0, TransmissionUpgradeLevel: 0, SteeringUpgradeLevel: 0, ChassisUpgradeLevel: 0, ImpactProtectionUpgradeLevel: 0 } in Genesis, Jupiter.<br/>
		/// </remarks>
		IRaceVehicleUpgradeSettings UpgradeSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponConfiguration: 'VehicleWeaponSystemConfiguration' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// Default: { Top: { Blueprint: null, UpgradeLevel: 0, AutoFire: false }, Right: { Blueprint: null, UpgradeLevel: 0, AutoFire: false }, Bottom: { Blueprint: null, UpgradeLevel: 0, AutoFire: false }, Left: { Blueprint: null, UpgradeLevel: 0, AutoFire: false } } in Genesis, Jupiter.<br/>
		/// </remarks>
		IVehicleWeaponSystemConfiguration WeaponConfiguration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomizationRecord: 'CarCustomizationRecord' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// Default: { Customization: null, Layers: null } in Genesis, Jupiter.<br/>
		/// </remarks>
		ICarCustomizationRecord CustomizationRecord
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideVehicleItemData: 'RaceVehicleItemData' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IRaceVehicleItemData? OverrideVehicleItemData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideVehicleStyle: 'StyleItemData' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IStyleItemData? OverrideVehicleStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideAdditionalItems: 'ItemData[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IItemData?> OverrideAdditionalItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverridePerformance: 'Float32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0.0 in Genesis.<br/>
		/// </remarks>
		float OverridePerformance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideGripValue: 'Int32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: -1 in Genesis.<br/>
		/// </remarks>
		int OverrideGripValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPlayer: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: false in Genesis.<br/>
		/// </remarks>
		bool IsPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
