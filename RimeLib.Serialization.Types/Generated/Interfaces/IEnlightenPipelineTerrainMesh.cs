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

/// <summary>EnlightenPipelineTerrainMesh, in Venice.</summary>
public interface IEnlightenPipelineTerrainMesh : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	AxisAlignedBox BoundingBox { get; set; }
	/// <summary>In Venice.</summary>
	uint LightMapResolution { get; set; }
	/// <summary>In Venice.</summary>
	string TerrainMeshName { get; set; }
	/// <summary>In Venice.</summary>
	Vec4 UvTransform { get; set; }
	/// <summary>In Venice.</summary>
	Vec2 UvTranslation { get; set; }
}
