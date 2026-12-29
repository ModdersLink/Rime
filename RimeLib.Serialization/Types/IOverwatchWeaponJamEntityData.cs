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
	/// OverwatchWeaponJamEntityData, declared in Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Jupiter.<br/>
	/// </remarks>
	public interface IOverwatchWeaponJamEntityData :
		IEntityData
	{
		/// <remarks>
		/// JamTimeSeconds: 'Float32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 0.0 in Jupiter.<br/>
		/// </remarks>
		float JamTimeSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleWeaponType: 'VehicleWeaponTypeAsset' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IVehicleWeaponTypeAsset? VehicleWeaponType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
