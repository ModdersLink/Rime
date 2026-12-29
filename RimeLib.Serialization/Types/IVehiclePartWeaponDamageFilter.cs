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
	/// VehiclePartWeaponDamageFilter, declared in Casablanca, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Kingston.<br/>
	/// </remarks>
	public interface IVehiclePartWeaponDamageFilter
	{
		/// <summary>
		/// The type of VehiclePartWeaponDamageFilter.WeaponUnlock, which differs between games.
		/// </summary>
		/// <remarks>
		/// IWeaponUnlockAsset?: 'WeaponUnlockAsset' from Casablanca.<br/>
		/// IUnlockAsset?: 'UnlockAsset' from Kingston.<br/>
		/// </remarks>
		public union WeaponUnlockUnion(IWeaponUnlockAsset?, IUnlockAsset?);

		/// <remarks>
		/// WeaponUnlock: 'WeaponUnlockAsset' in Casablanca, 'UnlockAsset' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		WeaponUnlockUnion WeaponUnlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HighestAllowableState: 'VehiclePartHealthState' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 3 in Casablanca, Kingston.<br/>
		/// </remarks>
		VehiclePartHealthState HighestAllowableState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
