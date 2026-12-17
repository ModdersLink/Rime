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

/// <summary>SensingSettings, in Venice, Warsaw.</summary>
public interface ISensingSettings : IAsset
{
	/// <summary>In Venice.</summary>
	double AttackerTrackTime { get; set; }
	/// <summary>In Venice.</summary>
	float BackgroundLoudnessFactor { get; set; }
	/// <summary>In Venice.</summary>
	IVisionBoxSettings CharacterVisionBoxSettings { get; set; }
	/// <summary>In Venice.</summary>
	float CloseExplosiveImpactDistance { get; set; }
	/// <summary>In Venice.</summary>
	float CloseFireImpactDistance { get; set; }
	/// <summary>In Venice.</summary>
	float CloseTrajectoryDistance { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISensingTemplateData> DefaultTemplate { get; set; }
	/// <summary>In Venice.</summary>
	float ImpactSenseDistance { get; set; }
	/// <summary>In Venice.</summary>
	double LineOfSightTestTime { get; set; }
	/// <summary>In Venice.</summary>
	float LuckModifier { get; set; }
	/// <summary>In Venice.</summary>
	int MaxRays { get; set; }
	/// <summary>In Venice.</summary>
	float MaxSize { get; set; }
	/// <summary>In Venice.</summary>
	float MaxSpeed { get; set; }
	/// <summary>In Venice.</summary>
	float MaxVolume { get; set; }
	/// <summary>In Venice.</summary>
	float MotionDistanceFactor { get; set; }
	/// <summary>In Venice.</summary>
	float MotionPeripheralityFactor { get; set; }
	/// <summary>In Venice.</summary>
	float MotionSizeFactor { get; set; }
	/// <summary>In Venice.</summary>
	float MotionSpeedFactor { get; set; }
	/// <summary>In Venice.</summary>
	float MovementModifier { get; set; }
	/// <summary>In Venice.</summary>
	double SensingTimeSpan { get; set; }
	/// <summary>In Venice.</summary>
	float SmokeSphereDuration { get; set; }
	/// <summary>In Venice.</summary>
	float SmokeSphereRadius { get; set; }
	/// <summary>In Venice.</summary>
	float SpawnOutOfLOSRadius { get; set; }
	/// <summary>In Venice.</summary>
	float SpawnOutOfLOSRaycastDistance { get; set; }
	/// <summary>In Venice.</summary>
	float SpawnOutOfLOSRaycastHeight { get; set; }
	/// <summary>In Venice.</summary>
	float SpawnOutOfLOSTraceDistance { get; set; }
	/// <summary>In Venice.</summary>
	IVisionBoxSettings VehicleVisionBoxSettings { get; set; }
	/// <summary>In Venice.</summary>
	float VolumeModifier { get; set; }
}
