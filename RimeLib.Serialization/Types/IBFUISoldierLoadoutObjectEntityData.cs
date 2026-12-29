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
	/// BFUISoldierLoadoutObjectEntityData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IBFUISoldierLoadoutObjectEntityData :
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
		/// StaticSoldierLoadout: 'BFUISoldierLoadoutStruct' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { SoldierClassGuid: "00000000-0000-0000-0000-000000000000", SoldierArchetypeGuid: "00000000-0000-0000-0000-000000000000", SoldierKitGuid: "00000000-0000-0000-0000-000000000000", SoldierBodyGuid: "00000000-0000-0000-0000-000000000000", SoldierAppearanceGuids: null, WeaponClassGuid: "00000000-0000-0000-0000-000000000000", WeaponGuid: "00000000-0000-0000-0000-000000000000", WeaponAppearanceGuids: null, WeaponModifierGuids: null } in Casablanca.<br/>
		/// </remarks>
		IBFUISoldierLoadoutStruct StaticSoldierLoadout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
