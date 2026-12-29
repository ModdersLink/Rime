///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// BFSpectator3pCameraInfoEntityData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IBFSpectator3pCameraInfoEntityData :
		ICameraTransformerEntityData
	{
		/// <remarks>
		/// CollisionWidthPadding: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0.05 in Casablanca.<br/>
		/// </remarks>
		float CollisionWidthPadding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControllableResult: 'QueryEntityResult' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { QueryEntityResultUniquID: 0, Unused: 0 } in Casablanca.<br/>
		/// </remarks>
		IQueryEntityResult ControllableResult
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleJointPitchDegrees: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: -5.0 in Casablanca.<br/>
		/// </remarks>
		float VehicleJointPitchDegrees
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleArmLengthScale: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 2.0 in Casablanca.<br/>
		/// </remarks>
		float VehicleArmLengthScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoldierCameraData: 'Spectator3pSoldierCameraData' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { StandState: { LocalOffset: { x: 0.0, y: 0.0, z: 0.0 }, WorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, MinArmLength: 0.5, MaxArmLength: 3.0, MinCameraArmPitchDegrees: -45.0, MaxCameraArmPitchDegrees: 80.0, MaxPitchDegrees: 65.0, PitchOverrideAngleDegrees: 0.0, LookAtBehavior: 4, LookAtDistance: 50.0, SoldierLocalOffsetTransitionTime: 0.2, SoldierWorldOffsetTransitionTime: 0.2, SoldierMaxArmLengthTransitionTime: 0.2, WorldRotationSmoothing: 0.0, UseRoll: false, UseYaw: true, UsePitch: true, ClampPitchToGround: true, UsePitchOverride: false }, CrouchState: { LocalOffset: { x: 0.0, y: 0.0, z: 0.0 }, WorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, MinArmLength: 0.5, MaxArmLength: 3.0, MinCameraArmPitchDegrees: -45.0, MaxCameraArmPitchDegrees: 80.0, MaxPitchDegrees: 65.0, PitchOverrideAngleDegrees: 0.0, LookAtBehavior: 4, LookAtDistance: 50.0, SoldierLocalOffsetTransitionTime: 0.2, SoldierWorldOffsetTransitionTime: 0.2, SoldierMaxArmLengthTransitionTime: 0.2, WorldRotationSmoothing: 0.0, UseRoll: false, UseYaw: true, UsePitch: true, ClampPitchToGround: true, UsePitchOverride: false }, ProneState: { LocalOffset: { x: 0.0, y: 0.0, z: 0.0 }, WorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, MinArmLength: 0.5, MaxArmLength: 3.0, MinCameraArmPitchDegrees: -45.0, MaxCameraArmPitchDegrees: 80.0, MaxPitchDegrees: 65.0, PitchOverrideAngleDegrees: 0.0, LookAtBehavior: 4, LookAtDistance: 50.0, SoldierLocalOffsetTransitionTime: 0.2, SoldierWorldOffsetTransitionTime: 0.2, SoldierMaxArmLengthTransitionTime: 0.2, WorldRotationSmoothing: 0.0, UseRoll: false, UseYaw: true, UsePitch: true, ClampPitchToGround: true, UsePitchOverride: false }, SprintStandState: { LocalOffset: { x: 0.0, y: 0.0, z: 0.0 }, WorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, MinArmLength: 0.5, MaxArmLength: 3.0, MinCameraArmPitchDegrees: -45.0, MaxCameraArmPitchDegrees: 80.0, MaxPitchDegrees: 65.0, PitchOverrideAngleDegrees: 0.0, LookAtBehavior: 4, LookAtDistance: 50.0, SoldierLocalOffsetTransitionTime: 0.2, SoldierWorldOffsetTransitionTime: 0.2, SoldierMaxArmLengthTransitionTime: 0.2, WorldRotationSmoothing: 0.0, UseRoll: false, UseYaw: true, UsePitch: true, ClampPitchToGround: true, UsePitchOverride: false }, SprintCrouchState: { LocalOffset: { x: 0.0, y: 0.0, z: 0.0 }, WorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, MinArmLength: 0.5, MaxArmLength: 3.0, MinCameraArmPitchDegrees: -45.0, MaxCameraArmPitchDegrees: 80.0, MaxPitchDegrees: 65.0, PitchOverrideAngleDegrees: 0.0, LookAtBehavior: 4, LookAtDistance: 50.0, SoldierLocalOffsetTransitionTime: 0.2, SoldierWorldOffsetTransitionTime: 0.2, SoldierMaxArmLengthTransitionTime: 0.2, WorldRotationSmoothing: 0.0, UseRoll: false, UseYaw: true, UsePitch: true, ClampPitchToGround: true, UsePitchOverride: false }, FreefallState: { LocalOffset: { x: 0.0, y: 0.0, z: 0.0 }, WorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, MinArmLength: 0.5, MaxArmLength: 3.0, MinCameraArmPitchDegrees: -45.0, MaxCameraArmPitchDegrees: 80.0, MaxPitchDegrees: 65.0, PitchOverrideAngleDegrees: 0.0, LookAtBehavior: 4, LookAtDistance: 50.0, SoldierLocalOffsetTransitionTime: 0.2, SoldierWorldOffsetTransitionTime: 0.2, SoldierMaxArmLengthTransitionTime: 0.2, WorldRotationSmoothing: 0.0, UseRoll: false, UseYaw: true, UsePitch: true, ClampPitchToGround: true, UsePitchOverride: false }, ParachuteState: { LocalOffset: { x: 0.0, y: 0.0, z: 0.0 }, WorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, MinArmLength: 0.5, MaxArmLength: 3.0, MinCameraArmPitchDegrees: -45.0, MaxCameraArmPitchDegrees: 80.0, MaxPitchDegrees: 65.0, PitchOverrideAngleDegrees: 0.0, LookAtBehavior: 4, LookAtDistance: 50.0, SoldierLocalOffsetTransitionTime: 0.2, SoldierWorldOffsetTransitionTime: 0.2, SoldierMaxArmLengthTransitionTime: 0.2, WorldRotationSmoothing: 0.0, UseRoll: false, UseYaw: true, UsePitch: true, ClampPitchToGround: true, UsePitchOverride: false }, SwimmingState: { LocalOffset: { x: 0.0, y: 0.0, z: 0.0 }, WorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, MinArmLength: 0.5, MaxArmLength: 3.0, MinCameraArmPitchDegrees: -45.0, MaxCameraArmPitchDegrees: 80.0, MaxPitchDegrees: 65.0, PitchOverrideAngleDegrees: 0.0, LookAtBehavior: 4, LookAtDistance: 50.0, SoldierLocalOffsetTransitionTime: 0.2, SoldierWorldOffsetTransitionTime: 0.2, SoldierMaxArmLengthTransitionTime: 0.2, WorldRotationSmoothing: 0.0, UseRoll: false, UseYaw: true, UsePitch: true, ClampPitchToGround: true, UsePitchOverride: false }, VaultingState: { LocalOffset: { x: 0.0, y: 0.0, z: 0.0 }, WorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, MinArmLength: 0.5, MaxArmLength: 3.0, MinCameraArmPitchDegrees: -45.0, MaxCameraArmPitchDegrees: 80.0, MaxPitchDegrees: 65.0, PitchOverrideAngleDegrees: 0.0, LookAtBehavior: 4, LookAtDistance: 50.0, SoldierLocalOffsetTransitionTime: 0.2, SoldierWorldOffsetTransitionTime: 0.2, SoldierMaxArmLengthTransitionTime: 0.2, WorldRotationSmoothing: 0.0, UseRoll: false, UseYaw: true, UsePitch: true, ClampPitchToGround: true, UsePitchOverride: false }, LadderState: { LocalOffset: { x: 0.0, y: 0.0, z: 0.0 }, WorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, MinArmLength: 0.5, MaxArmLength: 3.0, MinCameraArmPitchDegrees: -45.0, MaxCameraArmPitchDegrees: 80.0, MaxPitchDegrees: 65.0, PitchOverrideAngleDegrees: 0.0, LookAtBehavior: 4, LookAtDistance: 50.0, SoldierLocalOffsetTransitionTime: 0.2, SoldierWorldOffsetTransitionTime: 0.2, SoldierMaxArmLengthTransitionTime: 0.2, WorldRotationSmoothing: 0.0, UseRoll: false, UseYaw: true, UsePitch: true, ClampPitchToGround: true, UsePitchOverride: false }, ReviveState: { LocalOffset: { x: 0.0, y: 0.0, z: 0.0 }, WorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, MinArmLength: 0.5, MaxArmLength: 3.0, MinCameraArmPitchDegrees: -45.0, MaxCameraArmPitchDegrees: 80.0, MaxPitchDegrees: 65.0, PitchOverrideAngleDegrees: 0.0, LookAtBehavior: 4, LookAtDistance: 50.0, SoldierLocalOffsetTransitionTime: 0.2, SoldierWorldOffsetTransitionTime: 0.2, SoldierMaxArmLengthTransitionTime: 0.2, WorldRotationSmoothing: 0.0, UseRoll: false, UseYaw: true, UsePitch: true, ClampPitchToGround: true, UsePitchOverride: false }, ManDownState: { LocalOffset: { x: 0.0, y: 0.0, z: 0.0 }, WorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, MinArmLength: 0.5, MaxArmLength: 3.0, MinCameraArmPitchDegrees: -45.0, MaxCameraArmPitchDegrees: 80.0, MaxPitchDegrees: 65.0, PitchOverrideAngleDegrees: 0.0, LookAtBehavior: 4, LookAtDistance: 50.0, SoldierLocalOffsetTransitionTime: 0.2, SoldierWorldOffsetTransitionTime: 0.2, SoldierMaxArmLengthTransitionTime: 0.2, WorldRotationSmoothing: 0.0, UseRoll: false, UseYaw: true, UsePitch: true, ClampPitchToGround: true, UsePitchOverride: false }, DownedState: { LocalOffset: { x: 0.0, y: 0.0, z: 0.0 }, WorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, MinArmLength: 0.5, MaxArmLength: 3.0, MinCameraArmPitchDegrees: -45.0, MaxCameraArmPitchDegrees: 80.0, MaxPitchDegrees: 65.0, PitchOverrideAngleDegrees: 0.0, LookAtBehavior: 4, LookAtDistance: 50.0, SoldierLocalOffsetTransitionTime: 0.2, SoldierWorldOffsetTransitionTime: 0.2, SoldierMaxArmLengthTransitionTime: 0.2, WorldRotationSmoothing: 0.0, UseRoll: false, UseYaw: true, UsePitch: true, ClampPitchToGround: true, UsePitchOverride: false } } in Casablanca.<br/>
		/// </remarks>
		ISpectator3pSoldierCameraData SoldierCameraData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpectatorSoldierCameraData: 'Spectator3pSoldierCameraData' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { StandState: { LocalOffset: { x: 0.0, y: 0.0, z: 0.0 }, WorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, MinArmLength: 0.5, MaxArmLength: 3.0, MinCameraArmPitchDegrees: -45.0, MaxCameraArmPitchDegrees: 80.0, MaxPitchDegrees: 65.0, PitchOverrideAngleDegrees: 0.0, LookAtBehavior: 4, LookAtDistance: 50.0, SoldierLocalOffsetTransitionTime: 0.2, SoldierWorldOffsetTransitionTime: 0.2, SoldierMaxArmLengthTransitionTime: 0.2, WorldRotationSmoothing: 0.0, UseRoll: false, UseYaw: true, UsePitch: true, ClampPitchToGround: true, UsePitchOverride: false }, CrouchState: { LocalOffset: { x: 0.0, y: 0.0, z: 0.0 }, WorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, MinArmLength: 0.5, MaxArmLength: 3.0, MinCameraArmPitchDegrees: -45.0, MaxCameraArmPitchDegrees: 80.0, MaxPitchDegrees: 65.0, PitchOverrideAngleDegrees: 0.0, LookAtBehavior: 4, LookAtDistance: 50.0, SoldierLocalOffsetTransitionTime: 0.2, SoldierWorldOffsetTransitionTime: 0.2, SoldierMaxArmLengthTransitionTime: 0.2, WorldRotationSmoothing: 0.0, UseRoll: false, UseYaw: true, UsePitch: true, ClampPitchToGround: true, UsePitchOverride: false }, ProneState: { LocalOffset: { x: 0.0, y: 0.0, z: 0.0 }, WorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, MinArmLength: 0.5, MaxArmLength: 3.0, MinCameraArmPitchDegrees: -45.0, MaxCameraArmPitchDegrees: 80.0, MaxPitchDegrees: 65.0, PitchOverrideAngleDegrees: 0.0, LookAtBehavior: 4, LookAtDistance: 50.0, SoldierLocalOffsetTransitionTime: 0.2, SoldierWorldOffsetTransitionTime: 0.2, SoldierMaxArmLengthTransitionTime: 0.2, WorldRotationSmoothing: 0.0, UseRoll: false, UseYaw: true, UsePitch: true, ClampPitchToGround: true, UsePitchOverride: false }, SprintStandState: { LocalOffset: { x: 0.0, y: 0.0, z: 0.0 }, WorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, MinArmLength: 0.5, MaxArmLength: 3.0, MinCameraArmPitchDegrees: -45.0, MaxCameraArmPitchDegrees: 80.0, MaxPitchDegrees: 65.0, PitchOverrideAngleDegrees: 0.0, LookAtBehavior: 4, LookAtDistance: 50.0, SoldierLocalOffsetTransitionTime: 0.2, SoldierWorldOffsetTransitionTime: 0.2, SoldierMaxArmLengthTransitionTime: 0.2, WorldRotationSmoothing: 0.0, UseRoll: false, UseYaw: true, UsePitch: true, ClampPitchToGround: true, UsePitchOverride: false }, SprintCrouchState: { LocalOffset: { x: 0.0, y: 0.0, z: 0.0 }, WorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, MinArmLength: 0.5, MaxArmLength: 3.0, MinCameraArmPitchDegrees: -45.0, MaxCameraArmPitchDegrees: 80.0, MaxPitchDegrees: 65.0, PitchOverrideAngleDegrees: 0.0, LookAtBehavior: 4, LookAtDistance: 50.0, SoldierLocalOffsetTransitionTime: 0.2, SoldierWorldOffsetTransitionTime: 0.2, SoldierMaxArmLengthTransitionTime: 0.2, WorldRotationSmoothing: 0.0, UseRoll: false, UseYaw: true, UsePitch: true, ClampPitchToGround: true, UsePitchOverride: false }, FreefallState: { LocalOffset: { x: 0.0, y: 0.0, z: 0.0 }, WorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, MinArmLength: 0.5, MaxArmLength: 3.0, MinCameraArmPitchDegrees: -45.0, MaxCameraArmPitchDegrees: 80.0, MaxPitchDegrees: 65.0, PitchOverrideAngleDegrees: 0.0, LookAtBehavior: 4, LookAtDistance: 50.0, SoldierLocalOffsetTransitionTime: 0.2, SoldierWorldOffsetTransitionTime: 0.2, SoldierMaxArmLengthTransitionTime: 0.2, WorldRotationSmoothing: 0.0, UseRoll: false, UseYaw: true, UsePitch: true, ClampPitchToGround: true, UsePitchOverride: false }, ParachuteState: { LocalOffset: { x: 0.0, y: 0.0, z: 0.0 }, WorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, MinArmLength: 0.5, MaxArmLength: 3.0, MinCameraArmPitchDegrees: -45.0, MaxCameraArmPitchDegrees: 80.0, MaxPitchDegrees: 65.0, PitchOverrideAngleDegrees: 0.0, LookAtBehavior: 4, LookAtDistance: 50.0, SoldierLocalOffsetTransitionTime: 0.2, SoldierWorldOffsetTransitionTime: 0.2, SoldierMaxArmLengthTransitionTime: 0.2, WorldRotationSmoothing: 0.0, UseRoll: false, UseYaw: true, UsePitch: true, ClampPitchToGround: true, UsePitchOverride: false }, SwimmingState: { LocalOffset: { x: 0.0, y: 0.0, z: 0.0 }, WorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, MinArmLength: 0.5, MaxArmLength: 3.0, MinCameraArmPitchDegrees: -45.0, MaxCameraArmPitchDegrees: 80.0, MaxPitchDegrees: 65.0, PitchOverrideAngleDegrees: 0.0, LookAtBehavior: 4, LookAtDistance: 50.0, SoldierLocalOffsetTransitionTime: 0.2, SoldierWorldOffsetTransitionTime: 0.2, SoldierMaxArmLengthTransitionTime: 0.2, WorldRotationSmoothing: 0.0, UseRoll: false, UseYaw: true, UsePitch: true, ClampPitchToGround: true, UsePitchOverride: false }, VaultingState: { LocalOffset: { x: 0.0, y: 0.0, z: 0.0 }, WorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, MinArmLength: 0.5, MaxArmLength: 3.0, MinCameraArmPitchDegrees: -45.0, MaxCameraArmPitchDegrees: 80.0, MaxPitchDegrees: 65.0, PitchOverrideAngleDegrees: 0.0, LookAtBehavior: 4, LookAtDistance: 50.0, SoldierLocalOffsetTransitionTime: 0.2, SoldierWorldOffsetTransitionTime: 0.2, SoldierMaxArmLengthTransitionTime: 0.2, WorldRotationSmoothing: 0.0, UseRoll: false, UseYaw: true, UsePitch: true, ClampPitchToGround: true, UsePitchOverride: false }, LadderState: { LocalOffset: { x: 0.0, y: 0.0, z: 0.0 }, WorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, MinArmLength: 0.5, MaxArmLength: 3.0, MinCameraArmPitchDegrees: -45.0, MaxCameraArmPitchDegrees: 80.0, MaxPitchDegrees: 65.0, PitchOverrideAngleDegrees: 0.0, LookAtBehavior: 4, LookAtDistance: 50.0, SoldierLocalOffsetTransitionTime: 0.2, SoldierWorldOffsetTransitionTime: 0.2, SoldierMaxArmLengthTransitionTime: 0.2, WorldRotationSmoothing: 0.0, UseRoll: false, UseYaw: true, UsePitch: true, ClampPitchToGround: true, UsePitchOverride: false }, ReviveState: { LocalOffset: { x: 0.0, y: 0.0, z: 0.0 }, WorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, MinArmLength: 0.5, MaxArmLength: 3.0, MinCameraArmPitchDegrees: -45.0, MaxCameraArmPitchDegrees: 80.0, MaxPitchDegrees: 65.0, PitchOverrideAngleDegrees: 0.0, LookAtBehavior: 4, LookAtDistance: 50.0, SoldierLocalOffsetTransitionTime: 0.2, SoldierWorldOffsetTransitionTime: 0.2, SoldierMaxArmLengthTransitionTime: 0.2, WorldRotationSmoothing: 0.0, UseRoll: false, UseYaw: true, UsePitch: true, ClampPitchToGround: true, UsePitchOverride: false }, ManDownState: { LocalOffset: { x: 0.0, y: 0.0, z: 0.0 }, WorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, MinArmLength: 0.5, MaxArmLength: 3.0, MinCameraArmPitchDegrees: -45.0, MaxCameraArmPitchDegrees: 80.0, MaxPitchDegrees: 65.0, PitchOverrideAngleDegrees: 0.0, LookAtBehavior: 4, LookAtDistance: 50.0, SoldierLocalOffsetTransitionTime: 0.2, SoldierWorldOffsetTransitionTime: 0.2, SoldierMaxArmLengthTransitionTime: 0.2, WorldRotationSmoothing: 0.0, UseRoll: false, UseYaw: true, UsePitch: true, ClampPitchToGround: true, UsePitchOverride: false }, DownedState: { LocalOffset: { x: 0.0, y: 0.0, z: 0.0 }, WorldOffset: { x: 0.0, y: 0.0, z: 0.0 }, MinArmLength: 0.5, MaxArmLength: 3.0, MinCameraArmPitchDegrees: -45.0, MaxCameraArmPitchDegrees: 80.0, MaxPitchDegrees: 65.0, PitchOverrideAngleDegrees: 0.0, LookAtBehavior: 4, LookAtDistance: 50.0, SoldierLocalOffsetTransitionTime: 0.2, SoldierWorldOffsetTransitionTime: 0.2, SoldierMaxArmLengthTransitionTime: 0.2, WorldRotationSmoothing: 0.0, UseRoll: false, UseYaw: true, UsePitch: true, ClampPitchToGround: true, UsePitchOverride: false } } in Casablanca.<br/>
		/// </remarks>
		ISpectator3pSoldierCameraData SpectatorSoldierCameraData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleOffsetScale: 'Vec3' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca.<br/>
		/// </remarks>
		IVec3 VehicleOffsetScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CapturePointLookatOffset: 'Vec3' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca.<br/>
		/// Default: { x: 0.0, y: -5.0, z: 0.0 } in Casablanca.<br/>
		/// </remarks>
		IVec3 CapturePointLookatOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CapturePointLocalOffset: 'Vec3' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca.<br/>
		/// Default: { x: -1.0, y: 2.0, z: 0.0 } in Casablanca.<br/>
		/// </remarks>
		IVec3 CapturePointLocalOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeadquartersLookatOffset: 'Vec3' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca.<br/>
		/// Default: { x: 0.0, y: -5.0, z: 0.0 } in Casablanca.<br/>
		/// </remarks>
		IVec3 HeadquartersLookatOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeadquartersLocalOffset: 'Vec3' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca.<br/>
		/// Default: { x: -1.0, y: 2.0, z: 0.0 } in Casablanca.<br/>
		/// </remarks>
		IVec3 HeadquartersLocalOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleMinArmLength: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 2.0 in Casablanca.<br/>
		/// </remarks>
		float VehicleMinArmLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleLookAtDistance: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 50.0 in Casablanca.<br/>
		/// </remarks>
		float VehicleLookAtDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OrbitYawSpeedDegrees: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 20.0 in Casablanca.<br/>
		/// </remarks>
		float OrbitYawSpeedDegrees
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnPointCameraPitch: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: -20.0 in Casablanca.<br/>
		/// </remarks>
		float SpawnPointCameraPitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnPointMinArmLength: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0.5 in Casablanca.<br/>
		/// </remarks>
		float SpawnPointMinArmLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnPointMaxArmLength: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 100.0 in Casablanca.<br/>
		/// </remarks>
		float SpawnPointMaxArmLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsedAsSquadSpawnCamera: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool UsedAsSquadSpawnCamera
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleCameraCanRoll: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool VehicleCameraCanRoll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
