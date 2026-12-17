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

/// <summary>FogEffectState, in Venice, Warsaw.</summary>
public interface IFogEffectState : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	Vec4 Curve { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool Enable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float End { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 FogColor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec4 FogColorCurve { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float FogColorEnd { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float FogColorStart { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 ForwardLightScatteringColor { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ForwardLightScatteringEnabled { get; set; }
	/// <summary>In Warsaw.</summary>
	float ForwardLightScatteringExtinction { get; set; }
	/// <summary>In Warsaw.</summary>
	float ForwardLightScatteringMaxBlurLength { get; set; }
	/// <summary>In Warsaw.</summary>
	float ForwardLightScatteringPhaseG { get; set; }
	/// <summary>In Warsaw.</summary>
	float ForwardLightScatteringPresence { get; set; }
	/// <summary>In Warsaw.</summary>
	float ForwardLightScatteringSmoothness { get; set; }
	/// <summary>In Warsaw.</summary>
	float ForwardLightScatteringStrength { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float HeightFogAltitude { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float HeightFogDepth { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool HeightFogEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float HeightFogFollowCamera { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float HeightFogVisibilityRange { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Start { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TransparencyFadeClamp { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TransparencyFadeEnd { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TransparencyFadeStart { get; set; }
}
