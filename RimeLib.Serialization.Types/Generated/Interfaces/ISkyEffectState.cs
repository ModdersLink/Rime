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

/// <summary>SkyEffectState, in Venice, Warsaw.</summary>
public interface ISkyEffectState : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	ISkyCloudLayer CloudLayer1 { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	ISkyCloudLayer CloudLayer2 { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ITextureAsset> CloudLayerMaskTexture { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 CloudLayerSunColor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Enable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ITextureAsset> PanoramicAlphaTexture { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float PanoramicRotation { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ITextureAsset> PanoramicTexture { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float PanoramicTileFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float PanoramicUVMaxX { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float PanoramicUVMaxY { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float PanoramicUVMinX { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float PanoramicUVMinY { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float SkyGradientScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ITextureAsset> SkyGradientTexture { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ITextureAsset> StaticEnvmapTexture { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float SunScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float SunSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float WindDirection { get; set; }
}
