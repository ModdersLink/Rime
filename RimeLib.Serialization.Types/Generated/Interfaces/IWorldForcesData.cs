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

/// <summary>WorldForcesData, in Havana, Warsaw.</summary>
public interface IWorldForcesData : IProcessorData
{
	/// <summary>In Havana, Warsaw.</summary>
	float ForcesMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PerParticleRandomness { get; set; }
}
