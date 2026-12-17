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

/// <summary>VehicleSpawnStateEntityData, in Venice, Warsaw.</summary>
public interface IVehicleSpawnStateEntityData : IEntityData
{
	/// <summary>In Venice, Warsaw.</summary>
	uint EngineIndex { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float HeightOffset { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float InitialRpmModifier { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float InitialThrottle { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 InitialVelocity { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Radius { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float StartupDelayModifier { get; set; }
}
