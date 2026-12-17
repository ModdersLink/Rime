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

/// <summary>OutdoorLightEffectState, in Venice, Warsaw.</summary>
public interface IOutdoorLightEffectState : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	float CloudShadowCoverage { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool CloudShadowEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float CloudShadowExponent { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float CloudShadowSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec2 CloudShadowSpeed { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ITextureAsset> CloudShadowTexture { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Enable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 GroundColor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 SkyColor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float SkyLightAngleFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 SunColor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float SunRotationX { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float SunRotationY { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float SunShadowHeightScale { get; set; }
}
