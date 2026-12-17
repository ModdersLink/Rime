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

/// <summary>StatsCategoryVehicleData, in Havana, Venice, Warsaw.</summary>
public interface IStatsCategoryVehicleData : IStatsCategoryGuidData
{
	/// <summary>In Havana.</summary>
	uint FirstVehicleCustomizationId { get; set; }
	uint FirstVehicleId { get; set; }
}
