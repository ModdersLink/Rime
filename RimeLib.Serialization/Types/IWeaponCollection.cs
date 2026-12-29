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
	/// WeaponCollection, declared in Casablanca, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IWeaponCollection :
		IDataContainer
	{
		/// <remarks>
		/// Weapons: 'SoldierWeaponUnlockAsset[]' in Casablanca, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<ISoldierWeaponUnlockAsset?> Weapons
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
