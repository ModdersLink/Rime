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
	/// WeaponSwitchingOverride, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in PVZGW2, Blittable | Homogeneous | ValueType in PVZGW3.<br/>
	/// </remarks>
	public interface IWeaponSwitchingOverride
	{
		/// <summary>
		/// The type of WeaponSwitchingOverride.Action, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from PVZGW2.<br/>
		/// EntryInputAction: 'EntryInputAction' from PVZGW3.<br/>
		/// </remarks>
		public union ActionUnion(int, EntryInputAction);

		/// <remarks>
		/// FromWeapon: 'WeaponSwitchingEnum' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 13 in PVZGW2, 11 in PVZGW3.<br/>
		/// </remarks>
		WeaponSwitchingEnum FromWeapon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Action: 'Int32' in PVZGW2, 'EntryInputAction' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: -1341426433 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		ActionUnion Action
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
