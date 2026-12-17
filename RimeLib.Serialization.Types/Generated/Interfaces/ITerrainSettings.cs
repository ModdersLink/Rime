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

/// <summary>TerrainSettings, in Venice, Warsaw.</summary>
public interface ITerrainSettings : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	uint HeightQueryCacheSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint IntersectingModifiersMax { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ModifierDepthFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ModifierSlopeMax { get; set; }
	/// <summary>In Warsaw.</summary>
	uint ModifiersAppliedPerFrameMax { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint ModifiersCapacity { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ModifiersEnable { get; set; }
}
