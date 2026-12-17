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

/// <summary>EmitterTemplateData, in Havana, Venice, Warsaw.</summary>
public interface IEmitterTemplateData : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AcceptGlobalParameter1 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool AcceptGlobalParameter2 { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool AcceptGlobalParameter3 { get; set; }
	/// <summary>In Venice.</summary>
	bool ActAsPointLight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float BendingFactor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float BentNormalFactor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CameraBias { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool CameraSpace { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool CastPlanarReflectionEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CullFadeFarDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CullFadeFarRange { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CullFadeNearDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CullFadeNearRange { get; set; }
	float DistanceScaleFarValue { get; set; }
	float DistanceScaleLength { get; set; }
	float DistanceScaleNearValue { get; set; }
	bool Emissive { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	EmittableAlignment EmittableAlignment { get; set; }
	EmittableType EmittableType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool EmittableWindEvaluationEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	EmitterDrawOrder EmitterDrawOrder { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool EmitterWindEvaluationEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ExclusionVolumeCullEnable { get; set; }
	/// <summary>In Havana.</summary>
	float FacingRatioToAlpha { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool FogFade { get; set; }
	bool FollowSpawnSource { get; set; }
	bool ForceFullRes { get; set; }
	/// <summary>In Havana.</summary>
	bool ForceHalfRes { get; set; }
	bool ForceNiceSorting { get; set; }
	float GlobalLocalNormalBlendFactor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool GroupEmittersWithSameBaseTextureOnly { get; set; }
	bool KillParticlesWithEmitter { get; set; }
	float Lifetime { get; set; }
	uint LifetimeFrameCount { get; set; }
	float LightMultiplier { get; set; }
	float LightWrapAroundFactor { get; set; }
	bool LocalSpace { get; set; }
	uint MaxCount { get; set; }
	float MaxSpawnDistance { get; set; }
	CtrRef<IMeshAsset> Mesh { get; set; }
	float MeshCullingDistance { get; set; }
	float MinScreenArea { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinSpawnDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MotionStretchLengthClamp { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MotionStretchMultiplier { get; set; }
	/// <summary>In Venice.</summary>
	string Name { get; set; }
	bool Opaque { get; set; }
	float ParticleCullingFactor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IEffectParameter> PerParticleEffectParameters { get; set; }
	/// <summary>In Venice.</summary>
	Vec3 PointLightColor { get; set; }
	/// <summary>In Venice.</summary>
	Vec4 PointLightIntensity { get; set; }
	/// <summary>In Venice.</summary>
	float PointLightMaxClamp { get; set; }
	/// <summary>In Venice.</summary>
	float PointLightMinClamp { get; set; }
	/// <summary>In Venice.</summary>
	Vec3 PointLightPivot { get; set; }
	/// <summary>In Venice.</summary>
	float PointLightRadius { get; set; }
	/// <summary>In Venice.</summary>
	float PointLightRandomIntensityMax { get; set; }
	/// <summary>In Venice.</summary>
	float PointLightRandomIntensityMin { get; set; }
	/// <summary>In Havana.</summary>
	bool RecieveVertexShadows { get; set; }
	bool RepeatParticleSpawning { get; set; }
	CtrRef<IProcessorData> RootProcessor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ISurfaceShaderInstanceDataStruct Shader { get; set; }
	/// <summary>In Havana.</summary>
	bool SkipNearCameraFade { get; set; }
	float SoftParticlesFadeDistanceMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SpeedNormalizationValue { get; set; }
	float TimeScale { get; set; }
	bool TransparencySunShadowEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseOfCustomParamRandomSpawnValuesEnabled { get; set; }
	float VertexPixelLightingBlendFactor { get; set; }
	/// <summary>In Venice.</summary>
	float VisibleAfterDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WindSpeedNormalizationValue { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 WorldAlignmentDirection { get; set; }
	/// <summary>In Venice.</summary>
	List<float> ZOcclusionLookup { get; set; }
}
