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
	/// PVZSoldierWeaponsComponentData, declared in PVZGW1.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1.<br/>
	/// </remarks>
	public interface IPVZSoldierWeaponsComponentData :
		ISoldierWeaponsComponentData
	{
		/// <remarks>
		/// OverheatingValue: 'Float32' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 0.8 in PVZGW1.<br/>
		/// </remarks>
		float OverheatingValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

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
	}
}
