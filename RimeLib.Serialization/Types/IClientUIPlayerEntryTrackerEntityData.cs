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
	/// ClientUIPlayerEntryTrackerEntityData, declared in PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW3.<br/>
	/// </remarks>
	public interface IClientUIPlayerEntryTrackerEntityData :
		IEntityData
	{
		/// <remarks>
		/// CooldownWeaponSlot: 'WeaponSlot' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		WeaponSlot CooldownWeaponSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerEntryFilters: 'CategorySetData' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// Default: { Categories: null, Parents: null } in PVZGW3.<br/>
		/// </remarks>
		ICategorySetData PlayerEntryFilters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
