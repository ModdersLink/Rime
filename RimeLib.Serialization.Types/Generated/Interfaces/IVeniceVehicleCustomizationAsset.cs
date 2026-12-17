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

/// <summary>VeniceVehicleCustomizationAsset, in Havana, Venice, Warsaw.</summary>
public interface IVeniceVehicleCustomizationAsset : IVehicleCustomizationAsset
{
	VehicleCategory Category { get; set; }
	string NameSid { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int SpacerIndex { get; set; }
	/// <summary>In Havana.</summary>
	uint VehicleCustomizationItemHash { get; set; }
}
