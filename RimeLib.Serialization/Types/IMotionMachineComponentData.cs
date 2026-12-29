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
	/// MotionMachineComponentData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IMotionMachineComponentData :
		IDiceExpressionComponentData,
		I_type_0x65b9e0c7
	{
		/// <remarks>
		/// Properties: 'MotionMachineComponentProperties' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { requestList: null, AnalogInput: null, RequestLists: null, InputFilter: null, AngularAccelerations: null, SimplePlayerInput: null, SimpleInput: null, Accelerations: null, SupportInfo: { AttachIdChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, AttachModeChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, SupportedChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, DistanceToGroundChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, GroundMaterialChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, GroundVelocityChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, UpdateAttachInfoChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, GroundNormalChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, LocalGroundVelocityChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, _field_0x8281e85d: false }, DisableSleepingChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, Disable1pEntitySpaceChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, DistanceToWaterChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, AimPitch: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, WaterLevelChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, LocoPhaseChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, _field_0x21df63a5: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, CollisionModeOverride: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, SleepingCooldownChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, TerrainLevelChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, ExternalAcceleration: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, Velocity: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, DistanceToTerrainChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, KeepRootUprightChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, NewPhysicsActiveChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, _field_0x3e66fde5: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, DisableCorrectionSmoothingChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, ForceReplicatedPoseChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, InVehicleAimPitch: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, IsSleepingChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, AimYaw: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, DistanceToTerrainOrWaterChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, AngularVelocity: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, Position: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, IsFrozenChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, VelocityDamping: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, InVehicleAimYaw: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, AuthoritativeVelocity: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, PushSupportInfoToPhysics: false } in Glacier.<br/>
		/// </remarks>
		IMotionMachineComponentProperties Properties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Configuration: 'MotionMachineConfigurationData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMotionMachineConfigurationData? Configuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 2 in Glacier, Kingston.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportInfo: 'SupportInfo' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { GroundMaterialChannel: null, GroundVelocityChannel: null, SupportedChannel: null, DistanceToGroundChannel: null, GroundNormalChannel: null } in Kingston.<br/>
		/// </remarks>
		ISupportInfo SupportInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReplicatedUpdateDisabled: 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicBoolChannelData? ReplicatedUpdateDisabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Accelerations: 'CharacterStatePublicVec3ChannelData[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<ICharacterStatePublicVec3ChannelData?> Accelerations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimpleInput: 'InputToGameState[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IInputToGameState> SimpleInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputFilter: 'InputFilterItem[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IInputFilterItem> InputFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseAuthoritativeMotion: 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicBoolChannelData? UseAuthoritativeMotion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Position: 'CharacterStatePublicTransformChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicTransformChannelData? Position
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredPhysicsPoseChannel: 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicIntChannelData? DesiredPhysicsPoseChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChangingToPoseChannel: 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicIntChannelData? ChangingToPoseChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceReplicatedPoseChannel: 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicBoolChannelData? ForceReplicatedPoseChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocoAnimatable: 'CharacterStateOwnerData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStateOwnerData? LocoAnimatable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngularVelocity: 'CharacterStatePublicVec3ChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicVec3ChannelData? AngularVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionModeOverrideChannel: 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicIntChannelData? CollisionModeOverrideChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponMoveSpeedMultiplier: 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicFloatChannelData? WeaponMoveSpeedMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnalogInput: 'InputToFloatGameState[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IInputToFloatGameState> AnalogInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalAcceleration: 'CharacterStatePublicVec3ChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicVec3ChannelData? ExternalAcceleration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentPoseChannel: 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicIntChannelData? CurrentPoseChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredPoseChannel: 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicIntChannelData? DesiredPoseChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InVehicleAimYaw: 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicFloatChannelData? InVehicleAimYaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Velocity: 'CharacterStatePublicVec3ChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicVec3ChannelData? Velocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InVehicleAimPitch: 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicFloatChannelData? InVehicleAimPitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimYaw: 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicFloatChannelData? AimYaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngularAccelerations: 'CharacterStatePublicVec3ChannelData[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<ICharacterStatePublicVec3ChannelData?> AngularAccelerations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NewPhysicsActiveChannel: 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicBoolChannelData? NewPhysicsActiveChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionStateChannel: 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicIntChannelData? ActionStateChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponTypeChannel: 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicIntChannelData? WeaponTypeChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Disable1pEntitySpaceChannel: 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicBoolChannelData? Disable1pEntitySpaceChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimPitch: 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicFloatChannelData? AimPitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AuthoritativeVelocity: 'CharacterStatePublicVec3ChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicVec3ChannelData? AuthoritativeVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseGameDefinedStateMachine: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Kingston.<br/>
		/// </remarks>
		bool UseGameDefinedStateMachine
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PushSupportInfoToPhysics: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool PushSupportInfoToPhysics
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
