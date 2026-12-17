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

/// <summary>EnlightenComponentData, in Havana, Venice, Warsaw.</summary>
public interface IEnlightenComponentData : IComponentData
{
	float BounceScale { get; set; }
	float CullDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CullRadius { get; set; }
	/// <summary>In Venice.</summary>
	bool Enable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 OpaqueAlphaTestSimpleScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ITextureAsset> OverrideIrradianceChromaTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ITextureAsset> OverrideIrradianceLumaTexture { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 OverrideLightProbe { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<uint> PropertyOverrideMasks { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> PropertyOverrides { get; set; }
	Realm Realm { get; set; }
	Vec3 SkyBoxBackLightColor { get; set; }
	float SkyBoxBackLightColorSize { get; set; }
	float SkyBoxBackLightRotationX { get; set; }
	float SkyBoxBackLightRotationY { get; set; }
	bool SkyBoxEnable { get; set; }
	Vec3 SkyBoxGroundColor { get; set; }
	Vec3 SkyBoxSkyColor { get; set; }
	Vec3 SkyBoxSunLightColor { get; set; }
	float SkyBoxSunLightColorSize { get; set; }
	float SunScale { get; set; }
	Vec3 TerrainColor { get; set; }
}
