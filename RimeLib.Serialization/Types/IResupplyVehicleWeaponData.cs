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
	/// ResupplyVehicleWeaponData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IResupplyVehicleWeaponData :
		IBFWeaponData
	{
		/// <remarks>
		/// AmmoType: 'VehicleAmmoType' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		VehicleAmmoType AmmoType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResupplySound: 'SoundAsset' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		ISoundAsset? ResupplySound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoundKeepAliveTimer: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 1.0 in Casablanca.<br/>
		/// </remarks>
		float SoundKeepAliveTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
