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
	/// UINewThingWeaponAppearanceSlotOffers, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IUINewThingWeaponAppearanceSlotOffers :
		IUINewThingAsset
	{
		/// <remarks>
		/// Weapon: 'BFUIWeaponObject' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IBFUIWeaponObject? Weapon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Slot: 'UISoldierWeaponAppearanceSlot' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		UISoldierWeaponAppearanceSlot Slot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
