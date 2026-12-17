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

/// <summary>HudCameraShakeParams, in Havana, Warsaw.</summary>
public interface IHudCameraShakeParams : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	uint CameraShakeFilterSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CameraShakeMaxAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CameraShakeMinAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CameraShakeXScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CameraShakeYScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DisplacementPivotZ { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint JumpAndLandEffectFilterSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float JumpEffectDurationMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float JumpEffectDurationMin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float JumpEffectMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float JumpEffectMin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint LagFilterSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LandEffectDurationMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LandEffectDurationMin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LandEffectMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LandEffectMin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxDisplacementAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxDisplacementZ { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint WeaponDispersionFilterSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WeaponDispersionMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WeaponDispersionMin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WeaponDispersionScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WeaponLagXScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WeaponLagYScale { get; set; }
}
