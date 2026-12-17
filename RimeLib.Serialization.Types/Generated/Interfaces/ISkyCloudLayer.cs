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

/// <summary>SkyCloudLayer, in Venice, Warsaw.</summary>
public interface ISkyCloudLayer : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	float AlphaMul { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Altitude { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float AmbientLightIntensity { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 Color { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Rotation { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Speed { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float SunLightIntensity { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float SunLightPower { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ITextureAsset> Texture { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TileFactor { get; set; }
}
