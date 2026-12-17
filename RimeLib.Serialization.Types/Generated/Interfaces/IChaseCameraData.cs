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

/// <summary>ChaseCameraData, in Havana, Venice, Warsaw.</summary>
public interface IChaseCameraData : ITargetCameraData
{
	/// <summary>In Warsaw.</summary>
	bool AltBypassChaseCalculationsX { get; set; }
	/// <summary>In Warsaw.</summary>
	bool AltBypassChaseCalculationsY { get; set; }
	/// <summary>In Warsaw.</summary>
	bool AltBypassChaseCalculationsZ { get; set; }
	float AwayFromTargetForceScale { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool BypassChaseCalculations { get; set; }
	/// <summary>In Warsaw.</summary>
	bool BypassChaseCalculationsX { get; set; }
	/// <summary>In Warsaw.</summary>
	bool BypassChaseCalculationsY { get; set; }
	/// <summary>In Warsaw.</summary>
	bool BypassChaseCalculationsZ { get; set; }
	float CollisionRadius { get; set; }
	float ForceFieldForceScale { get; set; }
	float ForceFieldRadius { get; set; }
	bool HasCollision { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool HasCollisionAgainstTarget { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IgnoreCollisionInChaseCalculations { get; set; }
	bool InheritTargetVelocity { get; set; }
	bool KeepTargetPitch { get; set; }
	float LookDistanceInFrontOfTarget { get; set; }
	float LookDistanceScale { get; set; }
	float MaxDistance { get; set; }
	float MaxVelocity { get; set; }
	float MaxViewRotationAngleDeg { get; set; }
	float PillExpandSizeSpeedAcceleration { get; set; }
	float PillMaximumCollisionRadius { get; set; }
	float PillMinimumCollisionLength { get; set; }
	float PillMinimumCollisionRadius { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ResetDistance { get; set; }
	/// <summary>In Warsaw.</summary>
	string RollWithTargetOptionControl { get; set; }
	bool ShouldRollWithTarget { get; set; }
	float SnapDistance { get; set; }
	Vec3 TargetOffset { get; set; }
	float TargetRotationOffset { get; set; }
	Vec3 ToWantedPositionScale { get; set; }
	uint UpdateRate { get; set; }
	float VelocityDrag { get; set; }
	float WantedAngleDeg { get; set; }
	float WantedDistance { get; set; }
}
