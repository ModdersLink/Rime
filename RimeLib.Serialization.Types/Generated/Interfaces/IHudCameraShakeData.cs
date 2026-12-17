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

/// <summary>HudCameraShakeData, in Venice.</summary>
public interface IHudCameraShakeData : IUIComponentData
{
	/// <summary>In Venice.</summary>
	float CameraShakeMaxAngle { get; set; }
	/// <summary>In Venice.</summary>
	float CameraShakeMinAngle { get; set; }
	/// <summary>In Venice.</summary>
	float CameraShakeScale { get; set; }
	/// <summary>In Venice.</summary>
	uint FilterSize { get; set; }
	/// <summary>In Venice.</summary>
	float JumpEffectDurationMax { get; set; }
	/// <summary>In Venice.</summary>
	float JumpEffectDurationMin { get; set; }
	/// <summary>In Venice.</summary>
	float JumpEffectMax { get; set; }
	/// <summary>In Venice.</summary>
	float JumpEffectMin { get; set; }
	/// <summary>In Venice.</summary>
	float LandEffectDurationMax { get; set; }
	/// <summary>In Venice.</summary>
	float LandEffectDurationMin { get; set; }
	/// <summary>In Venice.</summary>
	float LandEffectMax { get; set; }
	/// <summary>In Venice.</summary>
	float LandEffectMin { get; set; }
	/// <summary>In Venice.</summary>
	float MaxDisplacement { get; set; }
	/// <summary>In Venice.</summary>
	float WeaponDispersionMax { get; set; }
	/// <summary>In Venice.</summary>
	float WeaponDispersionMin { get; set; }
	/// <summary>In Venice.</summary>
	float WeaponDispersionOffsetScale { get; set; }
	/// <summary>In Venice.</summary>
	float WeaponLagXScale { get; set; }
	/// <summary>In Venice.</summary>
	float WeaponLagYScale { get; set; }
}
