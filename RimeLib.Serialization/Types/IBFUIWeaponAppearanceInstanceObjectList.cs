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
	/// BFUIWeaponAppearanceInstanceObjectList, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IBFUIWeaponAppearanceInstanceObjectList :
		IUIObjectList
	{
		/// <remarks>
		/// WeaponAppearances: 'BFUIWeaponAppearanceInstanceObject[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IBFUIWeaponAppearanceInstanceObject?> WeaponAppearances
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
