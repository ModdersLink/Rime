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

/// <summary>SampleTextureData, in Havana, Venice, Warsaw.</summary>
public interface ISampleTextureData : IEvaluatorData
{
	Vec3 ColorIntensityMax { get; set; }
	Vec3 ColorIntensityMin { get; set; }
	List<Vec4> GradientData { get; set; }
	Vec2 TextureDimensions { get; set; }
	float TextureOriginU { get; set; }
	float TextureOriginV { get; set; }
}
