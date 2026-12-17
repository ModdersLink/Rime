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

/// <summary>AimingComponentData, in Havana, Warsaw.</summary>
public interface IAimingComponentData : IGameComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	float AngularTolerance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float OcclusionTimeout { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PitchVelocity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Range { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool TrackActivelySpottedTargets { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TrackHeatSignatureThreshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool TrackPassivelySpottedTargets { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float UnoccupiedTimeout { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float YawVelocity { get; set; }
}
