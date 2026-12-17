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

/// <summary>EnlightenState, in Venice, Warsaw.</summary>
public interface IEnlightenState : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	float BounceScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float OutputScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 SkyBoxBackLightColor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float SkyBoxBackLightColorSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float SkyBoxBackLightRotationX { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float SkyBoxBackLightRotationY { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SkyBoxEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 SkyBoxGroundColor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 SkyBoxSkyColor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 SkyBoxSunLightColor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float SkyBoxSunLightColorSize { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float SunScale { get; set; }
}
