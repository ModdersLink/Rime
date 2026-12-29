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
	/// PVZVehicleWeaponComponentData, declared in PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2.<br/>
	/// </remarks>
	public interface IPVZVehicleWeaponComponentData :
		IWeaponComponentData
	{
		/// <remarks>
		/// PVZWeaponsAnimationBinding: 'PVZWeaponsBinding' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// Default: { WeaponPrimingStarted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponFireStarted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TimeSinceFireStarted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponIsFiring: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SpawnedProjectile: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReloadTimeMultiplier: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ShootSpaceIndex: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW2.<br/>
		/// </remarks>
		IPVZWeaponsBinding PVZWeaponsAnimationBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireAndSwitchBackToPrevious: 'Boolean' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: false in PVZGW2.<br/>
		/// </remarks>
		bool FireAndSwitchBackToPrevious
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
