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

/// <summary>FogComponentData, in Havana, Venice, Warsaw.</summary>
public interface IFogComponentData : IComponentData
{
	Vec4 Curve { get; set; }
	bool Enable { get; set; }
	float End { get; set; }
	Vec3 FogColor { get; set; }
	Vec4 FogColorCurve { get; set; }
	bool FogColorEnable { get; set; }
	float FogColorEnd { get; set; }
	float FogColorStart { get; set; }
	float FogDistanceMultiplier { get; set; }
	bool FogGradientEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 ForwardLightScatteringColor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ForwardLightScatteringEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ForwardLightScatteringExtinction { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ForwardLightScatteringMaxBlurLength { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ForwardLightScatteringPhaseG { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ForwardLightScatteringPresence { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ForwardLightScatteringSmoothness { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ForwardLightScatteringStrength { get; set; }
	float HeightFogAltitude { get; set; }
	float HeightFogDepth { get; set; }
	bool HeightFogEnable { get; set; }
	float HeightFogFollowCamera { get; set; }
	float HeightFogVisibilityRange { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<uint> PropertyOverrideMasks { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> PropertyOverrides { get; set; }
	Realm Realm { get; set; }
	float Start { get; set; }
	float TransparencyFadeClamp { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec4 TransparencyFadeCurve { get; set; }
	float TransparencyFadeEnd { get; set; }
	float TransparencyFadeStart { get; set; }
}
