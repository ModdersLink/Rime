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
	/// PVZWeaponComponentData, declared in PVZGW1.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1.<br/>
	/// </remarks>
	public interface IPVZWeaponComponentData :
		IWeaponComponentData
	{
		/// <remarks>
		/// PvZWeaponsAnimationBinding: 'PvZWeaponsBinding' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// Default: { WeaponFireStarted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponIsFiring: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SpawnedProjectile: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReloadTimeMultiplier: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW1.<br/>
		/// </remarks>
		IPvZWeaponsBinding PvZWeaponsAnimationBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireAndSwitchBackToPrevious: 'Boolean' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: false in PVZGW1.<br/>
		/// </remarks>
		bool FireAndSwitchBackToPrevious
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
