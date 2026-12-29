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
	/// BFUIWeaponLoadoutObjectEntityData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IBFUIWeaponLoadoutObjectEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticWeaponLoadout: 'BFUIWeaponLoadoutStruct' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { WeaponClassGuid: "00000000-0000-0000-0000-000000000000", WeaponGuid: "00000000-0000-0000-0000-000000000000", WeaponAppearanceGuids: null, WeaponModifierGuids: null } in Casablanca.<br/>
		/// </remarks>
		IBFUIWeaponLoadoutStruct StaticWeaponLoadout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
