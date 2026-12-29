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
	/// BFUIVehicleWeaponObjectList, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IBFUIVehicleWeaponObjectList :
		IUIObjectList
	{
		/// <remarks>
		/// Weapons: 'BFUIVehicleWeaponObject[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IBFUIVehicleWeaponObject?> Weapons
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
