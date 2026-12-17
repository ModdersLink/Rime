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

/// <summary>EnlightenPipelineTerrain, in Venice.</summary>
public interface IEnlightenPipelineTerrain : IAsset
{
	/// <summary>In Venice.</summary>
	List<IEnlightenPipelineTerrainMesh> Meshes { get; set; }
}
