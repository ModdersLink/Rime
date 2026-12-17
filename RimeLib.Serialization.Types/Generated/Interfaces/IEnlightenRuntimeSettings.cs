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

/// <summary>EnlightenRuntimeSettings, in Havana, Venice, Warsaw.</summary>
public interface IEnlightenRuntimeSettings : ISystemSettings
{
	Vec3 AlbedoDefaultColor { get; set; }
	bool AlbedoForceColorEnable { get; set; }
	bool AlbedoForceUpdateEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool AllowLightmapTextureOverride { get; set; }
	bool CompensateSunShadowHeightScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool CubeMapConvolutionEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint CubeMapConvolutionSampleCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool CubeMapCpuMipMapGenerationEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CubeMapForceGlobalScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint CubeMapMaxUpdateCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool CubeMapMip0OnlyEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool CubeMapsEnable { get; set; }
	bool DrawDebugBackFaces { get; set; }
	bool DrawDebugColoringEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DrawDebugCubeMaps { get; set; }
	bool DrawDebugEntities { get; set; }
	bool DrawDebugLightProbeBoundingBoxes { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DrawDebugLightProbeGrid { get; set; }
	bool DrawDebugLightProbeOcclusion { get; set; }
	float DrawDebugLightProbeSize { get; set; }
	bool DrawDebugLightProbeStats { get; set; }
	bool DrawDebugLightProbes { get; set; }
	int DrawDebugSystemBoundingBoxEnable { get; set; }
	int DrawDebugSystemDependenciesEnable { get; set; }
	bool DrawDebugSystemsEnable { get; set; }
	bool DrawDebugTargetMeshes { get; set; }
	bool DrawDebugTextures { get; set; }
	bool DrawSolveTaskPerformance { get; set; }
	bool DrawWarningsEnable { get; set; }
	bool EmissiveEnable { get; set; }
	bool Enable { get; set; }
	bool ForceDynamic { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ForceUpdateStaticLightingBuffersEnable { get; set; }
	uint JobCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool JobsEnable { get; set; }
	bool LightMapsEnable { get; set; }
	bool LightProbeEnable { get; set; }
	bool LightProbeForceUpdate { get; set; }
	bool LightProbeJobsEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint LightProbeLookupTableGridRes { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint LightProbeMaxInstanceUpdateCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint LightProbeMaxSourceSolveCount { get; set; }
	/// <summary>In Venice.</summary>
	uint LightProbeMaxUpdateSolveCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool LightProbeNewSamplingEnable { get; set; }
	bool LocalLightCullingEnable { get; set; }
	bool LocalLightCustumFalloff { get; set; }
	float LocalLightForceRadius { get; set; }
	bool LocalLightsEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxPerFrameSolveTime { get; set; }
	uint MinSystemUpdateCount { get; set; }
	bool SaveRadiosityTexturesEnable { get; set; }
	bool ShadowsEnable { get; set; }
	float SkyBoxScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool SpotLightShadowsEnable { get; set; }
	float TemporalCoherenceThreshold { get; set; }
	bool TerrainMapEnable { get; set; }
}
