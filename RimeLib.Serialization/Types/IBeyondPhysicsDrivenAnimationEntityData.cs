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
	/// BeyondPhysicsDrivenAnimationEntityData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IBeyondPhysicsDrivenAnimationEntityData :
		IEntityData
	{
		/// <remarks>
		/// Binding: 'BeyondPhysicsDrivenAnimationEntityBinding' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { SlideFacingSlope: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, JumpPressTime: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, Sliding: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, CharacterTouchingStaticNormal: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, PhysicsYaw: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IsGroundDash: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, Position: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, SpringPhysicsInputLeftRight: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, MovementMode: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, Jump: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, MaxVelocity: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, SprintJump: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, GroundAngleAbsoluteDegrees: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DesiredVelocity: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ZeroGStateTimer: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, Orientation: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, Acceleration: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, RelativeStrafingAngleDegrees: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, TwoBoneLegsIKActive: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, GroundSupported: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, LockArmsToCameraWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, GroundNormal: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, GriefCooldown: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, PitchedRotationalVelocity: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, GroundAngleDegrees: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, PushingAgainstCollision: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, NearLedge: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, RotationalVelocity: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, GriefDetected: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, PrevPosition: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, RotationalAcceleration: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, SpringPhysicsInputUpDown: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, PhysicsInputLeftRight: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, GroundAngleRoll: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, Yaw: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, CharacterTouchingStaticCollision: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, CharacterRadius: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, InputLeftStickAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, CharacterStepHeight: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, OnMovingPlatform: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, InputLeftStickMagnitude: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, Slide: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, InputLeftRight: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, CharacterHeight: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IsDying: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, PhysicsInputUpDown: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IsAiControlled: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DeltaTwist: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, Sprint: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, TwoBoneArmsIKActive: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, GriefDetectCount: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, FalseSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, Velocity: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, LocalPlayer: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ForceStop: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, InputUpDown: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DesiresSwitchBack: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IsInGriefingMode: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, DesiredMovementVelocity: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, ZeroGState: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, GroundAngleFromNormal: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, FirstPerson: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, EnableHipsGroundAlignment: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, AirHoverEngaged: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, GroundDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, SurfaceVelocity: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Beyond.<br/>
		/// </remarks>
		IBeyondPhysicsDrivenAnimationEntityBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VelocityControlledGameState: 'AntRef' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond.<br/>
		/// </remarks>
		IAntRef VelocityControlledGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentPhysics: 'AntRef' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond.<br/>
		/// </remarks>
		IAntRef CurrentPhysics
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BeyondPhysicsState: 'AntRef' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond.<br/>
		/// </remarks>
		IAntRef BeyondPhysicsState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationEntitySpacePriority: 'Int32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		int AnimationEntitySpacePriority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 2 in Beyond.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSpineXFor1p: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool UseSpineXFor1p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
