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

/// <summary>VehicleAimerSettings, in Havana, Warsaw.</summary>
public interface IVehicleAimerSettings : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AimHigh { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsParabolic { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinPrecisionToFire { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool TrackBeyondTarget { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool TrackTowardsTarget { get; set; }
}
