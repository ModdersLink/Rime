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
	/// VehicleWeaponUserEventFilterEntityData, declared in Genesis, Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter.<br/>
	/// </remarks>
	public interface IVehicleWeaponUserEventFilterEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: 0 in Genesis, Jupiter.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleWeaponType: 'VehicleWeaponTypeAsset' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IVehicleWeaponTypeAsset? VehicleWeaponType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
