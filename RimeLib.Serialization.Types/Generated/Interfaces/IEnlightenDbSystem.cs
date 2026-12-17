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

/// <summary>EnlightenDbSystem, in Venice.</summary>
public interface IEnlightenDbSystem : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	uint AtlasStartX { get; set; }
	/// <summary>In Venice.</summary>
	uint AtlasStartY { get; set; }
	/// <summary>In Venice.</summary>
	AxisAlignedBox BoundingBox { get; set; }
	/// <summary>In Venice.</summary>
	IPrecomputeCache ClusteringCache { get; set; }
	/// <summary>In Venice.</summary>
	List<int> InputSystems { get; set; }
	/// <summary>In Venice.</summary>
	List<IEnlightenDbInstance> Instances { get; set; }
	/// <summary>In Venice.</summary>
	IPrecomputeCache LightTransportCache { get; set; }
	/// <summary>In Venice.</summary>
	uint OutputHeight { get; set; }
	/// <summary>In Venice.</summary>
	uint OutputWidth { get; set; }
	/// <summary>In Venice.</summary>
	uint PixelCount { get; set; }
	/// <summary>In Venice.</summary>
	float PixelSize { get; set; }
	/// <summary>In Venice.</summary>
	IPrecomputeCache PreClusteringCache { get; set; }
	/// <summary>In Venice.</summary>
	IPrecomputeCache SystemCache { get; set; }
	/// <summary>In Venice.</summary>
	int SystemId { get; set; }
	/// <summary>In Venice.</summary>
	bool TerrainSystem { get; set; }
	/// <summary>In Venice.</summary>
	IPrecomputeCache VisibilityCache { get; set; }
}
