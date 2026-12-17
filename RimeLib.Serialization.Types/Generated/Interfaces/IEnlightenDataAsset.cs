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

/// <summary>EnlightenDataAsset, in Havana, Venice, Warsaw.</summary>
public interface IEnlightenDataAsset : IAsset
{
	/// <summary>In Havana.</summary>
	float BackFaceTolerance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ClusterSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ResourceRef DatabaseResource { get; set; }
	CtrRef<ITextureAsset> DebugBackFaceTexture { get; set; }
	CtrRef<ITextureAsset> DebugChartTexture { get; set; }
	bool DynamicEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DynamicPs3Enable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DynamicXenonEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool EdgeStitchingEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool GridBasedSystemGeneration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint IrBudget { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint IrradianceQualityMultiplier { get; set; }
	bool LoadDebugData { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint MaxCpuThreadCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxPixelStitchingAngle { get; set; }
	/// <summary>In Venice.</summary>
	int MaxResolutionX { get; set; }
	/// <summary>In Venice.</summary>
	int MaxResolutionY { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int MaxSystemLightmapSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool PixelStitchingEnable { get; set; }
	/// <summary>In Havana.</summary>
	float SampleCullingThreshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint SamplesPerCluster { get; set; }
	CtrRef<ITextureAsset> SkyVisibilityTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float StitchingDistanceMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint SystemGridSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SystemInfluenceRadius { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int SystemLightmapSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool TerrainEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint TerrainProbeRes { get; set; }
	/// <summary>In Havana.</summary>
	float TriangleCullingThreshold { get; set; }
	float VisibilityThreshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool VoxelBasedLeafClustering { get; set; }
}
