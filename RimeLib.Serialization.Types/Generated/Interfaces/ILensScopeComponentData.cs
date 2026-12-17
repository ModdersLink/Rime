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

/// <summary>LensScopeComponentData, in Havana, Venice, Warsaw.</summary>
public interface ILensScopeComponentData : IComponentData
{
	Vec2 BlurCenter { get; set; }
	float BlurScale { get; set; }
	Vec3 ChromaticAberrationColor1 { get; set; }
	Vec3 ChromaticAberrationColor2 { get; set; }
	Vec2 ChromaticAberrationDisplacement1 { get; set; }
	Vec2 ChromaticAberrationDisplacement2 { get; set; }
	Vec2 ChromaticAberrationStrengths { get; set; }
	bool Enable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<uint> PropertyOverrideMasks { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> PropertyOverrides { get; set; }
	Vec2 RadialBlendDistanceCoefficients { get; set; }
	Realm Realm { get; set; }
}
