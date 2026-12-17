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

/// <summary>ZoomLevelData, in Havana, Venice, Warsaw.</summary>
public interface IZoomLevelData : IDataContainer
{
	bool AllowFieldOfViewScaling { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AttractPitchStrength { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AttractYawStrength { get; set; }
	float CameraImpulseMultiplier { get; set; }
	float DispersionMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DispersionRotation { get; set; }
	float FadeFromBlackDuration { get; set; }
	float FadeToBlackDuration { get; set; }
	bool FadeToBlackInZoomTransition { get; set; }
	float FieldOfView { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FieldOfViewSP { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IFOVTransitionData> FieldOfViewTransition { get; set; }
	float LookSpeedMultiplier { get; set; }
	float MoveSpeedMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	float MoveSpeedMultiplierMP { get; set; }
	ZoomLevelActivateEventType OnActivateEventType { get; set; }
	float RecoilFovMultiplier { get; set; }
	float RecoilMultiplier { get; set; }
	float ScreenExposureAreaScale { get; set; }
	float SprintLookSpeedMultiplier { get; set; }
	float StartFadeFromBlackAtTime { get; set; }
	float StartFadeToBlackAtTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SupportedSwayPitchMagnitude { get; set; }
	/// <summary>In Venice.</summary>
	float SupportedSwayPitchMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SupportedSwayYawMagnitude { get; set; }
	/// <summary>In Venice.</summary>
	float SupportedSwayYawMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SuppressedSwayMinFactor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SuppressedSwayPitchMagnitude { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SuppressedSwayYawMagnitude { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SwayPitchMagnitude { get; set; }
	/// <summary>In Venice.</summary>
	float SwayPitchMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SwayYawMagnitude { get; set; }
	/// <summary>In Venice.</summary>
	float SwayYawMultiplier { get; set; }
	float TimePitchMultiplier { get; set; }
	float TimeYawMultiplier { get; set; }
	bool UseFovSpecialisation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseWeaponMeshZoom1p { get; set; }
}
