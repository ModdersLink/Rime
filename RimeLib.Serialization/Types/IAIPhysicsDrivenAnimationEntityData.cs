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
	/// AIPhysicsDrivenAnimationEntityData, declared in Casablanca, Incom, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface IAIPhysicsDrivenAnimationEntityData :
		IEntityData
	{
		/// <remarks>
		/// Bindings: 'AIPhysicsDrivenAnimationBinding' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable in Casablanca, Incom, Walrus, none in Tunguska.<br/>
		/// Default: { IsAnimationControlled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AntCurrentSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Translation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RotationQuat: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OutMovementSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OutRelativeMove: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OutFacingAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OutRelativeFacingAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsPhysicsDrivenBehavior: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnablePhysicsMotion: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnableSteering: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Sprint: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GunDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimPitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AiAimPitchValue: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AiHasFocusAim: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, Tunguska, { IsAnimationControlled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AntCurrentSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Translation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RotationQuat: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OutMovementSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OutMove: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OutRelativeMove: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OutFacingAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OutRelativeFacingAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsPhysicsDrivenBehavior: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnablePhysicsMotion: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnableSteering: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Sprint: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GunDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GunDownWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimUpAndDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundNormal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Incom, Walrus.<br/>
		/// </remarks>
		IAIPhysicsDrivenAnimationBinding Bindings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocoSharedBindings: 'AISharedBinding' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable in Casablanca, Incom, Walrus, none in Tunguska.<br/>
		/// Default: { RelativeAim: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DesiredSteering: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IAISharedBinding LocoSharedBindings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputBindings: 'AIInputBinding' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { InputForward: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputBackward: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputLeft: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputExclusiveForward: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputExclusiveBackward: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputExclusiveLeft: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputExclusiveRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca.<br/>
		/// </remarks>
		IAIInputBinding InputBindings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveSpeedState: 'Int32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 0 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		int MoveSpeedState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotationSpeed: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 0.0 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float RotationSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartDecelDistance: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 0.0 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float StartDecelDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetPosition: 'Vec3' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IVec3 TargetPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Acceleration: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 8.25 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float Acceleration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Deceleration: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: -15.0 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float Deceleration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnterCoverDistance: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 1.0 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float EnterCoverDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotateToCoverDistance: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 2.5 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float RotateToCoverDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotateToScenarioDistance: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 1.0 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float RotateToScenarioDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FaceNextWaypointDistance: 'Float32' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: 0.0 in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		float FaceNextWaypointDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpwardSlopeVelocityLowerRange: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0.0 in Casablanca.<br/>
		/// </remarks>
		float UpwardSlopeVelocityLowerRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpwardSlopeVelocityUpperRange: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 4.4 in Casablanca.<br/>
		/// </remarks>
		float UpwardSlopeVelocityUpperRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpwardSlopeSpeedMultiplierLowerBounds: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 1.0 in Casablanca.<br/>
		/// </remarks>
		float UpwardSlopeSpeedMultiplierLowerBounds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpwardSlopeSpeedMultiplierUpperBounds: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0.75 in Casablanca.<br/>
		/// </remarks>
		float UpwardSlopeSpeedMultiplierUpperBounds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enable: 'Boolean' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		bool Enable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceSetTransform: 'Boolean' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		bool ForceSetTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableTargetTracking: 'Boolean' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		bool EnableTargetTracking
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveSpeedScale: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 1.0 in Incom, Walrus.<br/>
		/// </remarks>
		float MoveSpeedScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotationSpeedScale: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 1.0 in Incom, Walrus.<br/>
		/// </remarks>
		float RotationSpeedScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StopPhysicsLocoDistance: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0.0 in Incom, Walrus.<br/>
		/// </remarks>
		float StopPhysicsLocoDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
