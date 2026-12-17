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

/// <summary>SpotLightEntityData, in Havana, Venice, Warsaw.</summary>
public interface ISpotLightEntityData : ILocalLightEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	QualityScalableEnabled CastShadows { get; set; }
	bool CastShadowsEnable { get; set; }
	QualityLevel CastShadowsMinLevel { get; set; }
	float ConeInnerAngle { get; set; }
	float ConeOuterAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	QualityScalableEnabled FrustumAsCone { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool FrustumAsConeAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FrustumAsConeIntensityScale { get; set; }
	float FrustumAspect { get; set; }
	float FrustumFov { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float NearPlane { get; set; }
	float OrthoHeight { get; set; }
	float OrthoWidth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ShadowCullDistance { get; set; }
	/// <summary>In Havana.</summary>
	float ShadowFadeDistance { get; set; }
	/// <summary>In Havana.</summary>
	float ShadowIntensity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ShadowRadius { get; set; }
	SpotLightShape Shape { get; set; }
	CtrRef<ITextureAsset> Texture { get; set; }
}
