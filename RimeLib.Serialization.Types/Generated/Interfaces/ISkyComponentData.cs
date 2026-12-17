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

/// <summary>SkyComponentData, in Havana, Venice, Warsaw.</summary>
public interface ISkyComponentData : IComponentData
{
	float BrightnessScale { get; set; }
	float CloudLayer1AlphaMul { get; set; }
	float CloudLayer1Altitude { get; set; }
	float CloudLayer1AmbientLightIntensity { get; set; }
	Vec3 CloudLayer1Color { get; set; }
	float CloudLayer1Rotation { get; set; }
	float CloudLayer1Speed { get; set; }
	float CloudLayer1SunLightIntensity { get; set; }
	float CloudLayer1SunLightPower { get; set; }
	CtrRef<ITextureAsset> CloudLayer1Texture { get; set; }
	float CloudLayer1TileFactor { get; set; }
	float CloudLayer2AlphaMul { get; set; }
	float CloudLayer2Altitude { get; set; }
	float CloudLayer2AmbientLightIntensity { get; set; }
	Vec3 CloudLayer2Color { get; set; }
	float CloudLayer2Rotation { get; set; }
	float CloudLayer2Speed { get; set; }
	float CloudLayer2SunLightIntensity { get; set; }
	float CloudLayer2SunLightPower { get; set; }
	CtrRef<ITextureAsset> CloudLayer2Texture { get; set; }
	float CloudLayer2TileFactor { get; set; }
	CtrRef<ITextureAsset> CloudLayerMaskTexture { get; set; }
	Vec3 CloudLayerSunColor { get; set; }
	float CustomEnvmapAmbient { get; set; }
	float CustomEnvmapScale { get; set; }
	CtrRef<ITextureAsset> CustomEnvmapTexture { get; set; }
	bool Enable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IndirectCubeMapOverride { get; set; }
	CtrRef<ITextureAsset> PanoramicAlphaTexture { get; set; }
	float PanoramicRotation { get; set; }
	CtrRef<ITextureAsset> PanoramicTexture { get; set; }
	float PanoramicTileFactor { get; set; }
	float PanoramicUVMaxX { get; set; }
	float PanoramicUVMaxY { get; set; }
	float PanoramicUVMinX { get; set; }
	float PanoramicUVMinY { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<uint> PropertyOverrideMasks { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> PropertyOverrides { get; set; }
	Realm Realm { get; set; }
	float SkyEnvmap8BitTexScale { get; set; }
	/// <summary>In Havana.</summary>
	float SkyEnvmapScale { get; set; }
	CtrRef<ITextureAsset> SkyGradientTexture { get; set; }
	float SkyVisibilityExponent { get; set; }
	float StaticEnvmapScale { get; set; }
	CtrRef<ITextureAsset> StaticEnvmapTexture { get; set; }
	float SunScale { get; set; }
	float SunSize { get; set; }
}
