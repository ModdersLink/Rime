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

/// <summary>EmitterSystemSettings, in Venice, Warsaw.</summary>
public interface IEmitterSystemSettings : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	bool CollisionRayCastEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	uint CollisionRayCastMaxCount { get; set; }
	/// <summary>In Venice.</summary>
	int DebugOverdrawCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint DrawBoundingBoxes { get; set; }
	/// <summary>In Warsaw.</summary>
	uint DrawDebugAtlasMiplevel { get; set; }
	/// <summary>In Warsaw.</summary>
	int DrawDebugAtlasTextureIndex { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugBaseAtlas { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugNormalAtlas { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawDebugRayCastCollision { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool DrawProjectedBoxes { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint DrawStats { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DrawTransforms { get; set; }
	/// <summary>In Warsaw.</summary>
	QualityLevel EmitterQualityLevel { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Enable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EnableFixedDelta { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EnableFixedTimeStep { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EnableJobs { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EnableRendering { get; set; }
	/// <summary>In Warsaw.</summary>
	int ForceJobCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float GlobalResetStartTimeInterval { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MeshCullingDistance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MeshDrawBoundingBoxes { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint MeshDrawCountLimit { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MeshDrawCullStats { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MeshDrawTransforms { get; set; }
	/// <summary>In Warsaw.</summary>
	uint MeshMaxCount { get; set; }
	/// <summary>In Warsaw.</summary>
	bool MeshPlanarReflectionEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MeshRenderingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MeshShadowEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MeshStreamingPriorityMultiplier { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MinScreenArea { get; set; }
	/// <summary>In Warsaw.</summary>
	float ProcessJobYieldTime { get; set; }
	/// <summary>In Warsaw.</summary>
	uint ProximityPhysicsEntitiesMaxCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool QuadClipScaleEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool QuadCloudVertexShadowsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool QuadColorShaderCostsEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool QuadEnableCustomShader { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool QuadEnableOpaque { get; set; }
	/// <summary>In Venice.</summary>
	bool QuadEnableOverdrawRendering { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool QuadEnableRendering { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool QuadEnableSorting { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool QuadEnableWireframe { get; set; }
	/// <summary>In Venice.</summary>
	bool QuadEnableZOcclusion { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool QuadGroupsJoinAll { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool QuadGroupsJoinNiceAndSimple { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool QuadGroupsJoinNone { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool QuadHalfResEnable { get; set; }
	/// <summary>In Venice.</summary>
	float QuadHalfResSlice1ThresholdHigh { get; set; }
	/// <summary>In Venice.</summary>
	float QuadHalfResSlice1ThresholdLow { get; set; }
	/// <summary>In Venice.</summary>
	float QuadHalfResSlice2ThresholdHigh { get; set; }
	/// <summary>In Venice.</summary>
	float QuadHalfResSlice2ThresholdLow { get; set; }
	/// <summary>In Warsaw.</summary>
	uint QuadMaxCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float QuadNearFadeDistance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool QuadNiceRenderingEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool QuadPlanarReflectionEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool QuadPointLightsEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	bool QuadResourceSyncJobEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool QuadSimpleRenderingEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool QuadSpotLightsEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int QuadTechnique { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool QuadVertexShadowsEnable { get; set; }
	/// <summary>In Venice.</summary>
	float QuadZOcclusionBias { get; set; }
	/// <summary>In Warsaw.</summary>
	float ScreenAreaCullingEnd { get; set; }
	/// <summary>In Warsaw.</summary>
	float ScreenAreaCullingMaxMultiplier { get; set; }
	/// <summary>In Warsaw.</summary>
	float ScreenAreaCullingMaxTotalArea { get; set; }
	/// <summary>In Warsaw.</summary>
	float ScreenAreaCullingMinTotalArea { get; set; }
	/// <summary>In Warsaw.</summary>
	float ScreenAreaCullingStart { get; set; }
	/// <summary>In Warsaw.</summary>
	uint SkipUpdateMaxCount { get; set; }
	/// <summary>In Warsaw.</summary>
	float TemplateTimeoutTime { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TimeScale { get; set; }
	/// <summary>In Warsaw.</summary>
	bool UpdateJobEnable { get; set; }
	/// <summary>In Warsaw.</summary>
	float VisibleJobYieldTime { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ZBufferCullEnable { get; set; }
}
