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

/// <summary>PlanarReflectionComponentData, in Havana, Venice, Warsaw.</summary>
public interface IPlanarReflectionComponentData : IComponentData
{
	bool Enable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 GroundColorReflection { get; set; }
	float GroundHeight { get; set; }
	BlurFilter HorizontalBlurFilter { get; set; }
	float HorizontalDeviation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 KeyColorReflection { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool OverideOutdoorLightColors { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<uint> PropertyOverrideMasks { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> PropertyOverrides { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 SkyColorReflection { get; set; }
	bool SkyRenderEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool TerrainReflectionsEnable { get; set; }
	BlurFilter VerticalBlurFilter { get; set; }
	float VerticalDeviation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ViewDistance { get; set; }
}
