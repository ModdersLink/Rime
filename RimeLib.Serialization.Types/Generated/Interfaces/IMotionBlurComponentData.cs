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

/// <summary>MotionBlurComponentData, in Havana, Venice, Warsaw.</summary>
public interface IMotionBlurComponentData : IComponentData
{
	float CutoffGradientScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool MotionBlurCentered { get; set; }
	float MotionBlurCutoffRadius { get; set; }
	bool MotionBlurEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MotionBlurScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<uint> PropertyOverrideMasks { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> PropertyOverrides { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec2 RadialBlurCenter { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool RadialBlurEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RadialBlurOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RadialBlurScale { get; set; }
	Realm Realm { get; set; }
}
