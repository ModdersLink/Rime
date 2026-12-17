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

/// <summary>SoldierCameraComponentData, in Havana, Venice, Warsaw.</summary>
public interface ISoldierCameraComponentData : IComponentData
{
	bool AuthoritativeEyePosition { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ICamera1pBinding Camera1pBinding { get; set; }
	/// <summary>In Venice.</summary>
	ICameraBinding CameraBinding { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ICameraCommonBinding CameraCommonBinding { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CharacterCameraForwardAxis CameraForwardAxis { get; set; }
	RefArray<ITargetCameraData> Cameras { get; set; }
	bool DisableAiming { get; set; }
	float ExplosionImpulseMultiplier { get; set; }
	float ForceFieldOfView { get; set; }
	float PitchTiltStrength { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Roll { get; set; }
	float StrafeTiltStrength { get; set; }
}
