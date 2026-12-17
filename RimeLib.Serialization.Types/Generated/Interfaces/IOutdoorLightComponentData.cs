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

/// <summary>OutdoorLightComponentData, in Havana, Venice, Warsaw.</summary>
public interface IOutdoorLightComponentData : IComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	TextureAddress CloudShadowAddressingMode { get; set; }
	float CloudShadowCoverage { get; set; }
	bool CloudShadowEnable { get; set; }
	float CloudShadowExponent { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool CloudShadowIsTopDown { get; set; }
	float CloudShadowSize { get; set; }
	Vec2 CloudShadowSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CloudShadowStartFade { get; set; }
	CtrRef<ITextureAsset> CloudShadowTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CloudShadowsFadeDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec2 CloudXZTranslation { get; set; }
	bool Enable { get; set; }
	/// <summary>In Havana.</summary>
	bool EnableShadowScreenAreaCulling { get; set; }
	Vec3 GroundColor { get; set; }
	/// <summary>In Havana.</summary>
	bool OverrideShadowEnable { get; set; }
	/// <summary>In Havana.</summary>
	bool OverrideSpotlightShadoowEnable { get; set; }
	/// <summary>In Havana.</summary>
	uint OverrideSpotlightShadowQuality { get; set; }
	/// <summary>In Havana.</summary>
	float OverrideSpotlightShadowmapPoissonFilterScale { get; set; }
	/// <summary>In Havana.</summary>
	bool OverrideSpotlightShadowmapPoissonFilterScaleEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<uint> PropertyOverrideMasks { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> PropertyOverrides { get; set; }
	Realm Realm { get; set; }
	/// <summary>In Havana.</summary>
	float ShadowFirstSliceScale { get; set; }
	/// <summary>In Havana.</summary>
	float ShadowScreenAreaCullScale { get; set; }
	/// <summary>In Havana.</summary>
	float ShadowSecondSliceScale { get; set; }
	/// <summary>In Havana.</summary>
	uint ShadowSliceCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ShadowSunRotationEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ShadowSunRotationX { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ShadowSunRotationY { get; set; }
	Vec3 SkyColor { get; set; }
	float SkyEnvmapShadowScale { get; set; }
	float SkyLightAngleFactor { get; set; }
	Vec3 SunColor { get; set; }
	float SunRotationX { get; set; }
	float SunRotationY { get; set; }
	float SunShadowHeightScale { get; set; }
	float SunSpecularScale { get; set; }
	float TranslucencyAmbient { get; set; }
	float TranslucencyDistortion { get; set; }
	float TranslucencyPower { get; set; }
	float TranslucencyScale { get; set; }
}
