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

/// <summary>SniperLensScopeFilterData, in Venice.</summary>
public interface ISniperLensScopeFilterData : IScopeFilterData
{
	/// <summary>In Venice.</summary>
	Vec2 BlurCenter { get; set; }
	/// <summary>In Venice.</summary>
	float BlurScale { get; set; }
	/// <summary>In Venice.</summary>
	Vec3 ChromaticAberrationColor1 { get; set; }
	/// <summary>In Venice.</summary>
	Vec3 ChromaticAberrationColor2 { get; set; }
	/// <summary>In Venice.</summary>
	Vec2 ChromaticAberrationDisplacement1 { get; set; }
	/// <summary>In Venice.</summary>
	Vec2 ChromaticAberrationDisplacement2 { get; set; }
	/// <summary>In Venice.</summary>
	Vec2 ChromaticAberrationStrengths { get; set; }
	/// <summary>In Venice.</summary>
	IColorTintData ColorTintData { get; set; }
	/// <summary>In Venice.</summary>
	Vec2 RadialBlendDistanceCoefficients { get; set; }
}
