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

/// <summary>LocalLightEntityData, in Havana, Venice, Warsaw.</summary>
public interface ILocalLightEntityData : ISpatialEntityData
{
	float AttenuationOffset { get; set; }
	Vec3 Color { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DirectLightEnable { get; set; }
	EnlightenColorMode EnlightenColorMode { get; set; }
	Vec3 EnlightenColorScale { get; set; }
	bool EnlightenEnable { get; set; }
	/// <summary>In Havana.</summary>
	float Gen3IntensityScale { get; set; }
	/// <summary>In Havana.</summary>
	float Gen3RadiusScale { get; set; }
	float Intensity { get; set; }
	Vec3 ParticleColorScale { get; set; }
	float Radius { get; set; }
	bool SpecularEnable { get; set; }
	bool Visible { get; set; }
}
