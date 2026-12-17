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

/// <summary>VeniceExplosionEntityData, in Havana, Venice, Warsaw.</summary>
public interface IVeniceExplosionEntityData : IExplosionEntityData
{
	bool IsCausingSuppression { get; set; }
	bool SpotsOnExplode { get; set; }
	bool UnspotsOnExplode { get; set; }
	float UnspottableTime { get; set; }
}
