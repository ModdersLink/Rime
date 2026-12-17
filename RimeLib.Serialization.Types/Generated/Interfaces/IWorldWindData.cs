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

/// <summary>WorldWindData, in Havana, Warsaw.</summary>
public interface IWorldWindData : IProcessorData
{
	/// <summary>In Havana, Warsaw.</summary>
	float PerParticleRandomness { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WindMultiplier { get; set; }
}
