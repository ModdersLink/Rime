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

/// <summary>AlternateSpawnEntityData, in Havana, Venice, Warsaw.</summary>
public interface IAlternateSpawnEntityData : ISpatialEntityData
{
	bool Enabled { get; set; }
	float Priority { get; set; }
	TeamId Team { get; set; }
}
