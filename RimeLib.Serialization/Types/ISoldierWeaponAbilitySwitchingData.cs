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
	/// SoldierWeaponAbilitySwitchingData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ISoldierWeaponAbilitySwitchingData :
		IAbilitySwitchingData
	{
		/// <remarks>
		/// OutOfAmmo: 'SoldierWeaponAbilitySwitchingOutOfAmmo' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { _field_0xf3042ae2: null, Behavior: 0, DestroyBehavior: 0, WaitForZoomOut: false } in Glacier.<br/>
		/// </remarks>
		ISoldierWeaponAbilitySwitchingOutOfAmmo OutOfAmmo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4b66f171: 'PackedEnumerationInt[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IPackedEnumerationInt> _field_0x4b66f171
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreviousCycleIndices: 'SoldierWeaponAbilityCycleIndex[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<SoldierWeaponAbilityCycleIndex> PreviousCycleIndices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NextCycleIndices: 'SoldierWeaponAbilityCycleIndex[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<SoldierWeaponAbilityCycleIndex> NextCycleIndices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Action: 'EntryInputAction' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 899534898 in Glacier.<br/>
		/// </remarks>
		EntryInputAction Action
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CycleIndex: 'SoldierWeaponAbilityCycleIndex' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		SoldierWeaponAbilityCycleIndex CycleIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Prio: 'SoldierWeaponAbilitySwitchingPrio' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		SoldierWeaponAbilitySwitchingPrio Prio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NextCycleIndex: 'SoldierWeaponAbilityCycleIndex' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		SoldierWeaponAbilityCycleIndex NextCycleIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreviousCycleIndex: 'SoldierWeaponAbilityCycleIndex' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		SoldierWeaponAbilityCycleIndex PreviousCycleIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireSwitchBack: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool FireSwitchBack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
