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

/// <summary>ExplosionPackVehicleProximityTrigger, in Havana, Warsaw.</summary>
public interface IExplosionPackVehicleProximityTrigger : IExplosionPackTrigger
{
	/// <summary>In Havana, Warsaw.</summary>
	float ActivationDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Radius { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseDetailedCollisionCheck { get; set; }
}
