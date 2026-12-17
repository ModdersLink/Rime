///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>SoldierWeaponSwitchingData, in Havana, Venice, Warsaw.</summary>
public interface ISoldierWeaponSwitchingData : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	IList<WeaponSwitchingEnum> AutoDropSlots { get; set; }
	List<IDirectWeaponSwitchingMapData> DirectSwitchMap { get; set; }
	/// <summary>In Havana.</summary>
	List<int> ScrollableWeapons { get; set; }
	List<IWeaponSwitchingMapData> SwitchMap { get; set; }
	/// <summary>In Venice.</summary>
	float SwitchToGadgetCooldownTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int ToggleAction { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ToggleMaxHoldTime { get; set; }
}
