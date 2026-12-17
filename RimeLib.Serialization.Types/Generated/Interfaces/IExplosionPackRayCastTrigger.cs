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

/// <summary>ExplosionPackRayCastTrigger, in Havana.</summary>
public interface IExplosionPackRayCastTrigger : IExplosionPackTrigger
{
	/// <summary>In Havana.</summary>
	float ActivationDelay { get; set; }
	/// <summary>In Havana.</summary>
	float Distance { get; set; }
	/// <summary>In Havana.</summary>
	float ExtraDistanceForClientEndpoint { get; set; }
}
