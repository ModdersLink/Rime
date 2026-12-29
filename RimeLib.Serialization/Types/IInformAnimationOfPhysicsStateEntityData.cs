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
	/// InformAnimationOfPhysicsStateEntityData, declared in Casablanca, Incom, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IInformAnimationOfPhysicsStateEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PerAnimatableBinding: 'InformAnimationOfPhysicsPerAnimatableBinding' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Incom, Walrus, none in Tunguska, Whiteshark.<br/>
		/// Default: { PhysicsMotionTarget: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ForceSetTrajectory: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LockArmsToCameraWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, Tunguska, Whiteshark, { PhysicsMotionTarget: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ForceSetTrajectory: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LockArmsToCameraWeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Requested3P: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Incom, Walrus.<br/>
		/// </remarks>
		IInformAnimationOfPhysicsPerAnimatableBinding PerAnimatableBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommonBinding: 'InformAnimationOfPhysicsCommonBinding' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Incom, Walrus, none in Tunguska, Whiteshark.<br/>
		/// Default: { AimLeftRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimUpDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Crouch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InAir: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Skydive: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Parachute: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Swim: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Sliding: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PhysicsState: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputBackward: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputForward: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputLeft: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HasInput: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputExclusiveBackward: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputExclusiveForward: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputExclusiveLeft: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputExclusiveRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsEnemy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Jump: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeanLeftRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Prone: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Sprint: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AllowSprintSlide: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PoseTransitionTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundSupported: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundNormal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundAngleZ: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundAngleX: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundAngleFromNormal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundLeftAngleFromNormal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TrajectoryAngleFromNormal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TrajectoryLeftAngleFromNormal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsClientAnimatable: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CustomizationScreen: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Minimal3pServer: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VerticalImpact: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VerticalImpactSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FalseSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WindDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WindStrength: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WaterDepth: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EyeWaterDepth: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DesiredRelativeMovementAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, { AimLeftRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimUpDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Crouch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InAir: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Skydive: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Parachute: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Swim: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PhysicsState: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputBackward: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputForward: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputLeft: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputExclusiveBackward: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputExclusiveForward: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputExclusiveLeft: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputExclusiveRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsEnemy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Jump: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeanLeftRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Prone: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Sprint: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundSupported: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundNormal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundAngleZ: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundAngleX: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundAngleFromNormal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundLeftAngleFromNormal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsClientAnimatable: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VerticalImpact: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VerticalImpactSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FalseSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WindDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WindStrength: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WaterDepth: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EyeWaterDepth: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DesiredRelativeMovementAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Incom, Walrus, { AimLeftRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimUpDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Crouch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InAir: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Skydive: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Parachute: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Swim: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Sliding: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PhysicsState: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputBackward: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputForward: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputLeft: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputExclusiveBackward: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputExclusiveForward: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputExclusiveLeft: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputExclusiveRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsEnemy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Jump: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeanLeftRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Prone: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Sprint: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AllowSprintSlide: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundSupported: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundNormal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundAngleZ: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundAngleX: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundAngleFromNormal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundLeftAngleFromNormal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsClientAnimatable: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CustomizationScreen: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Minimal3pServer: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VerticalImpact: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VerticalImpactSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FalseSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WindDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WindStrength: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WaterDepth: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EyeWaterDepth: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DesiredRelativeMovementAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Tunguska, { AimLeftRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimUpDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Crouch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InAir: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Skydive: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Parachute: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Swim: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PhysicsState: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputBackward: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputForward: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputLeft: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputExclusiveBackward: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputExclusiveForward: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputExclusiveLeft: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InputExclusiveRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsEnemy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Jump: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LeanLeftRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Prone: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Sprint: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundSupported: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundNormal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundAngleZ: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundAngleX: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundAngleFromNormal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundLeftAngleFromNormal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsClientAnimatable: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CustomizationScreen: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Minimal3pServer: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VerticalImpact: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VerticalImpactSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FalseSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WindDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WindStrength: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WaterDepth: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EyeWaterDepth: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DesiredRelativeMovementAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Whiteshark.<br/>
		/// </remarks>
		IInformAnimationOfPhysicsCommonBinding CommonBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationEntitySpacePriority: 'Int32' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		int AnimationEntitySpacePriority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlwaysEnabled: 'Boolean' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: false in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool AlwaysEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSpineXFor1p: 'Boolean' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool UseSpineXFor1p
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
