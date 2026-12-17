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

/// <summary>WeaponSwitchingMapData, in Havana, Venice, Warsaw.</summary>
public interface IWeaponSwitchingMapData : IEbxSerializable
{
	bool FireAndSwitchBackToPrev { get; set; }
	WeaponSwitchingEnum FromWeapon { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxHoldTime { get; set; }
	IList<WeaponSwitchingEnum> ToWeapon { get; set; }
}
