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

/// <summary>TerrainData, in Havana, Venice, Warsaw.</summary>
public interface ITerrainData : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	bool DestructionMaskEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ResourceRef TerrainLayerCombinationsResource { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<ITerrainLayerData> TerrainLayers { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ResourceRef TerrainStreamingTreeResource { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ResourceRef VisualResource { get; set; }
}
