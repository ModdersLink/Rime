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

/// <summary>HavanaVehicleWaypointData, in Havana.</summary>
public interface IHavanaVehicleWaypointData : IVehicleWaypointData
{
	/// <summary>In Havana.</summary>
	bool AllowPowerSlide { get; set; }
	/// <summary>In Havana.</summary>
	IMaterialDecl Material { get; set; }
	/// <summary>In Havana.</summary>
	float Radius { get; set; }
}
