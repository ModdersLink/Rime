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
	/// UIClassWeaponSetList, declared in PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW3.<br/>
	/// </remarks>
	public interface IUIClassWeaponSetList :
		IDataContainer
	{
		/// <remarks>
		/// WeaponSets: 'UIClassWeaponSet[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IUIClassWeaponSet?> WeaponSets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
