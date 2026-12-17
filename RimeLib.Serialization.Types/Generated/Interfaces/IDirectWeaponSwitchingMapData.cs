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

/// <summary>DirectWeaponSwitchingMapData, in Havana, Venice, Warsaw.</summary>
public interface IDirectWeaponSwitchingMapData : IEbxSerializable
{
	bool FireAndSwitchBackToPrev { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxHoldTime { get; set; }
	float PreventMeleeRepeatTime { get; set; }
	float SwitchBackToPrevMaxTimePressed { get; set; }
	WeaponSwitchingEnum ToWeapon { get; set; }
	bool UseQuickSwitch { get; set; }
}
