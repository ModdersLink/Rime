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
	/// BFUIWeaponClassObjectList, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IBFUIWeaponClassObjectList :
		IUIObjectList
	{
		/// <remarks>
		/// Classes: 'BFUIWeaponClassObject[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IBFUIWeaponClassObject?> Classes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
