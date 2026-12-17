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

/// <summary>TeamData, in Havana, Venice, Warsaw.</summary>
public interface ITeamData : ITeamAsset
{
	FactionId Faction { get; set; }
	CtrRef<ICharacterBlueprint> Soldier { get; set; }
	RefArray<ICharacterCustomizationAsset> SoldierCustomization { get; set; }
	RefArray<IVehicleCustomizationAsset> VehicleCustomization { get; set; }
}
