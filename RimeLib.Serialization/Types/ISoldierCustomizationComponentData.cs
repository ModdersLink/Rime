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
	/// SoldierCustomizationComponentData, declared in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Havana, Incom, PVZGW1, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ISoldierCustomizationComponentData :
		ICharacterCustomizationComponentData
	{
		/// <remarks>
		/// CustomizationWeaponOverride: 'SoldierWeaponUnlockAsset' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		ISoldierWeaponUnlockAsset? CustomizationWeaponOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
