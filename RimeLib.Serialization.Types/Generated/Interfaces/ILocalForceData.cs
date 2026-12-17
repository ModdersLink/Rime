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

/// <summary>LocalForceData, in Havana, Venice, Warsaw.</summary>
public interface ILocalForceData : IProcessorData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool EmitterLocalSpaceForce { get; set; }
	Vec3 LocalForce { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PerParticleRandomness { get; set; }
}
