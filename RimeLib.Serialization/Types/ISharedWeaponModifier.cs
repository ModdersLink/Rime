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
	/// SharedWeaponModifier, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface ISharedWeaponModifier :
		IWeaponModifierBase
	{
		/// <remarks>
		/// SharedWeaponIdHash: 'UInt32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		uint SharedWeaponIdHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SharedWithWeaponIdHash: 'UInt32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		uint SharedWithWeaponIdHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AltReloadInfo: 'ReloadInfo' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// Default: { MaxAmmoCountInWeapon: -1, MinAmmoCountInWeapon: -1, ReloadType: 1, ReloadThreshold: 0.75, ReloadSpeed: 1.0, ReloadDelay: 0.0, BridgeDelay: 0.0, ReloadTime: 3.6, ReloadTimeBulletsLeft: -1.0, PostReloadDelay: 0.0, ReloadTimerArray: null } in Casablanca, { MaxAmmoCountInWeapon: -1, MinAmmoCountInWeapon: -1, ReloadType: 1, ReloadThreshold: 0.75, ReloadDelay: 0.0, BridgeDelay: 0.0, ReloadTime: 3.6, ReloadTimeBulletsLeft: -1.0, PostReloadDelay: 0.0, ReloadTimerArray: null } in Tunguska.<br/>
		/// </remarks>
		IReloadInfo AltReloadInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AltBoltActionTime: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float AltBoltActionTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecrementAmmoOnSwitchFromSharedWeapon: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool DecrementAmmoOnSwitchFromSharedWeapon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseAltReloadInfo: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool UseAltReloadInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseAltBoltActionTime: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool UseAltBoltActionTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
