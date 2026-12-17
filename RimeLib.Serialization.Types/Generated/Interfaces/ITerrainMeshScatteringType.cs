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

/// <summary>TerrainMeshScatteringType, in Havana, Venice, Warsaw.</summary>
public interface ITerrainMeshScatteringType : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	float Damping { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IQualityScalableFloat Density { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint FirstSpawnLevel { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint Identifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Mass { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec2 MaxScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec2 MinScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ScaleRandomness { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Stiffness { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WindScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WindWiggle { get; set; }
}
