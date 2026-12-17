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

/// <summary>TurbulanceData, in Havana, Venice, Warsaw.</summary>
public interface ITurbulanceData : IProcessorData
{
	float Intensity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	TurbulenceNoiseType NoiseType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float OctavePersistence { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int Octaves { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PerParticleRandomness { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PeriodSpace { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TurbulenceForceAsInstantVelocity { get; set; }
}
