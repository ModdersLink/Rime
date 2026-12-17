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

/// <summary>AntDynamicAvoidanceBinding, in Havana, Venice, Warsaw.</summary>
public interface IAntDynamicAvoidanceBinding : IEbxSerializable
{
	IAntRef DistanceUntilCollision { get; set; }
	IAntRef NormalizedVelocity { get; set; }
	IAntRef Speed { get; set; }
	IAntRef TimeUntilCollision { get; set; }
}
