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
	/// WeaponCrosshairTypeModifier, declared in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, PVZGW1, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, PVZGW1, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IWeaponCrosshairTypeModifier :
		IWeaponModifierBase
	{
		/// <remarks>
		/// CrosshairType: 'CrosshairTypeAsset' in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, PVZGW1, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Havana, Incom, Jupiter, Kingston, PVZGW1, Pamplona, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ICrosshairTypeAsset? CrosshairType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
