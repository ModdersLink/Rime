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
	/// ControllerEvalComponentData, declared in Casablanca, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IControllerEvalComponentData :
		IIExternalCharacterStateControlComponentData,
		IGameComponentData
	{
		/// <summary>
		/// The type of ControllerEvalComponentData.NewPhysicsActiveChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicBoolChannelData?: 'CharacterStatePublicBoolChannelData' from Kingston.<br/>
		/// </remarks>
		public union NewPhysicsActiveChannelUnion(IBoolChannelData?, ICharacterStatePublicBoolChannelData?);

		/// <summary>
		/// The type of ControllerEvalComponentData.Disable1pEntitySpaceChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicBoolChannelData?: 'CharacterStatePublicBoolChannelData' from Kingston.<br/>
		/// </remarks>
		public union Disable1pEntitySpaceChannelUnion(IBoolChannelData?, ICharacterStatePublicBoolChannelData?);

		/// <summary>
		/// The type of ControllerEvalComponentData.Velocity, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3ChannelData?: 'Vec3ChannelData' from Casablanca, Incom, Walrus.<br/>
		/// ICharacterStatePublicVec3ChannelData?: 'CharacterStatePublicVec3ChannelData' from Kingston.<br/>
		/// </remarks>
		public union VelocityUnion(IVec3ChannelData?, ICharacterStatePublicVec3ChannelData?);

		/// <summary>
		/// The type of ControllerEvalComponentData.AngularVelocity, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3ChannelData?: 'Vec3ChannelData' from Casablanca, Incom, Walrus.<br/>
		/// ICharacterStatePublicVec3ChannelData?: 'CharacterStatePublicVec3ChannelData' from Kingston.<br/>
		/// </remarks>
		public union AngularVelocityUnion(IVec3ChannelData?, ICharacterStatePublicVec3ChannelData?);

		/// <summary>
		/// The type of ControllerEvalComponentData.AimYaw, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Incom, Walrus.<br/>
		/// ICharacterStatePublicFloatChannelData?: 'CharacterStatePublicFloatChannelData' from Kingston.<br/>
		/// </remarks>
		public union AimYawUnion(IFloatChannelData?, ICharacterStatePublicFloatChannelData?);

		/// <summary>
		/// The type of ControllerEvalComponentData.AimPitch, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Incom, Walrus.<br/>
		/// ICharacterStatePublicFloatChannelData?: 'CharacterStatePublicFloatChannelData' from Kingston.<br/>
		/// </remarks>
		public union AimPitchUnion(IFloatChannelData?, ICharacterStatePublicFloatChannelData?);

		/// <summary>
		/// The type of ControllerEvalComponentData.InVehicleAimYaw, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicFloatChannelData?: 'CharacterStatePublicFloatChannelData' from Kingston.<br/>
		/// </remarks>
		public union InVehicleAimYawUnion(IFloatChannelData?, ICharacterStatePublicFloatChannelData?);

		/// <summary>
		/// The type of ControllerEvalComponentData.InVehicleAimPitch, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicFloatChannelData?: 'CharacterStatePublicFloatChannelData' from Kingston.<br/>
		/// </remarks>
		public union InVehicleAimPitchUnion(IFloatChannelData?, ICharacterStatePublicFloatChannelData?);

		/// <summary>
		/// The type of ControllerEvalComponentData.Position, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITransformChannelData?: 'TransformChannelData' from Casablanca, Incom, Walrus.<br/>
		/// ICharacterStatePublicTransformChannelData?: 'CharacterStatePublicTransformChannelData' from Kingston.<br/>
		/// </remarks>
		public union PositionUnion(ITransformChannelData?, ICharacterStatePublicTransformChannelData?);

		/// <summary>
		/// The type of ControllerEvalComponentData.Accelerations, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IVec3ChannelData?&gt;: 'Vec3ChannelData[]' from Casablanca, Incom, Walrus.<br/>
		/// IList&lt;ICharacterStatePublicVec3ChannelData?&gt;: 'CharacterStatePublicVec3ChannelData[]' from Kingston.<br/>
		/// </remarks>
		public union AccelerationsUnion(IList<IVec3ChannelData?>, IList<ICharacterStatePublicVec3ChannelData?>);

		/// <summary>
		/// The type of ControllerEvalComponentData.AngularAccelerations, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IVec3ChannelData?&gt;: 'Vec3ChannelData[]' from Casablanca.<br/>
		/// IList&lt;ICharacterStatePublicVec3ChannelData?&gt;: 'CharacterStatePublicVec3ChannelData[]' from Kingston.<br/>
		/// </remarks>
		public union AngularAccelerationsUnion(IList<IVec3ChannelData?>, IList<ICharacterStatePublicVec3ChannelData?>);

		/// <summary>
		/// The type of ControllerEvalComponentData.ExternalAcceleration, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3ChannelData?: 'Vec3ChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicVec3ChannelData?: 'CharacterStatePublicVec3ChannelData' from Kingston.<br/>
		/// </remarks>
		public union ExternalAccelerationUnion(IVec3ChannelData?, ICharacterStatePublicVec3ChannelData?);

		/// <summary>
		/// The type of ControllerEvalComponentData.AuthoritativeVelocity, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3ChannelData?: 'Vec3ChannelData' from Casablanca, Incom, Walrus.<br/>
		/// ICharacterStatePublicVec3ChannelData?: 'CharacterStatePublicVec3ChannelData' from Kingston.<br/>
		/// </remarks>
		public union AuthoritativeVelocityUnion(IVec3ChannelData?, ICharacterStatePublicVec3ChannelData?);

		/// <summary>
		/// The type of ControllerEvalComponentData.UseAuthoritativeMotion, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca, Incom, Walrus.<br/>
		/// ICharacterStatePublicBoolChannelData?: 'CharacterStatePublicBoolChannelData' from Kingston.<br/>
		/// </remarks>
		public union UseAuthoritativeMotionUnion(IBoolChannelData?, ICharacterStatePublicBoolChannelData?);

		/// <summary>
		/// The type of ControllerEvalComponentData.DesiredPoseChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IIntChannelData?: 'IntChannelData' from Casablanca, Incom, Walrus.<br/>
		/// ICharacterStatePublicIntChannelData?: 'CharacterStatePublicIntChannelData' from Kingston.<br/>
		/// </remarks>
		public union DesiredPoseChannelUnion(IIntChannelData?, ICharacterStatePublicIntChannelData?);

		/// <summary>
		/// The type of ControllerEvalComponentData.ChangingToPoseChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IIntChannelData?: 'IntChannelData' from Casablanca, Incom, Walrus.<br/>
		/// ICharacterStatePublicIntChannelData?: 'CharacterStatePublicIntChannelData' from Kingston.<br/>
		/// </remarks>
		public union ChangingToPoseChannelUnion(IIntChannelData?, ICharacterStatePublicIntChannelData?);

		/// <summary>
		/// The type of ControllerEvalComponentData.CurrentPoseChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IIntChannelData?: 'IntChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicIntChannelData?: 'CharacterStatePublicIntChannelData' from Kingston.<br/>
		/// </remarks>
		public union CurrentPoseChannelUnion(IIntChannelData?, ICharacterStatePublicIntChannelData?);

		/// <summary>
		/// The type of ControllerEvalComponentData.CollisionModeOverrideChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IIntChannelData?: 'IntChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicIntChannelData?: 'CharacterStatePublicIntChannelData' from Kingston.<br/>
		/// </remarks>
		public union CollisionModeOverrideChannelUnion(IIntChannelData?, ICharacterStatePublicIntChannelData?);

		/// <summary>
		/// The type of ControllerEvalComponentData.ForceReplicatedPoseChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicBoolChannelData?: 'CharacterStatePublicBoolChannelData' from Kingston.<br/>
		/// </remarks>
		public union ForceReplicatedPoseChannelUnion(IBoolChannelData?, ICharacterStatePublicBoolChannelData?);

		/// <summary>
		/// The type of ControllerEvalComponentData.ReplicatedUpdateDisabled, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca, Walrus.<br/>
		/// ICharacterStatePublicBoolChannelData?: 'CharacterStatePublicBoolChannelData' from Kingston.<br/>
		/// </remarks>
		public union ReplicatedUpdateDisabledUnion(IBoolChannelData?, ICharacterStatePublicBoolChannelData?);

		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 2 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocoAnimatable: 'CharacterStateOwnerData' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		ICharacterStateOwnerData? LocoAnimatable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimpleInput: 'InputToGameState[]' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IList<IInputToGameState> SimpleInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputFilter: 'InputFilterItem[]' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IList<IInputFilterItem> InputFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnalogInput: 'InputToFloatGameState[]' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IList<IInputToFloatGameState> AnalogInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NewPhysicsActiveChannel: 'BoolChannelData' in Casablanca, 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		NewPhysicsActiveChannelUnion NewPhysicsActiveChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Disable1pEntitySpaceChannel: 'BoolChannelData' in Casablanca, 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		Disable1pEntitySpaceChannelUnion Disable1pEntitySpaceChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Velocity: 'Vec3ChannelData' in Casablanca, Incom, Walrus, 'CharacterStatePublicVec3ChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		VelocityUnion Velocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngularVelocity: 'Vec3ChannelData' in Casablanca, Incom, Walrus, 'CharacterStatePublicVec3ChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		AngularVelocityUnion AngularVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimYaw: 'FloatChannelData' in Casablanca, Incom, Walrus, 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		AimYawUnion AimYaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimPitch: 'FloatChannelData' in Casablanca, Incom, Walrus, 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		AimPitchUnion AimPitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InVehicleAimYaw: 'FloatChannelData' in Casablanca, 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		InVehicleAimYawUnion InVehicleAimYaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InVehicleAimPitch: 'FloatChannelData' in Casablanca, 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		InVehicleAimPitchUnion InVehicleAimPitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Position: 'TransformChannelData' in Casablanca, Incom, Walrus, 'CharacterStatePublicTransformChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		PositionUnion Position
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Accelerations: 'Vec3ChannelData[]' in Casablanca, Incom, Walrus, 'CharacterStatePublicVec3ChannelData[]' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		AccelerationsUnion Accelerations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngularAccelerations: 'Vec3ChannelData[]' in Casablanca, 'CharacterStatePublicVec3ChannelData[]' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		AngularAccelerationsUnion AngularAccelerations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalAcceleration: 'Vec3ChannelData' in Casablanca, 'CharacterStatePublicVec3ChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		ExternalAccelerationUnion ExternalAcceleration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponMoveSpeedMultiplier: 'FloatChannelData' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IFloatChannelData? WeaponMoveSpeedMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AuthoritativeVelocity: 'Vec3ChannelData' in Casablanca, Incom, Walrus, 'CharacterStatePublicVec3ChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		AuthoritativeVelocityUnion AuthoritativeVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseAuthoritativeMotion: 'BoolChannelData' in Casablanca, Incom, Walrus, 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		UseAuthoritativeMotionUnion UseAuthoritativeMotion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredPhysicsPoseChannel: 'IntChannelData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IIntChannelData? DesiredPhysicsPoseChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredPoseChannel: 'IntChannelData' in Casablanca, Incom, Walrus, 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		DesiredPoseChannelUnion DesiredPoseChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChangingToPoseChannel: 'IntChannelData' in Casablanca, Incom, Walrus, 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		ChangingToPoseChannelUnion ChangingToPoseChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentPoseChannel: 'IntChannelData' in Casablanca, 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		CurrentPoseChannelUnion CurrentPoseChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponTypeChannel: 'IntChannelData' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IIntChannelData? WeaponTypeChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionModeOverrideChannel: 'IntChannelData' in Casablanca, 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		CollisionModeOverrideChannelUnion CollisionModeOverrideChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterRequestList: 'CharacterStateRequestListData' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		ICharacterStateRequestListData? CharacterRequestList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterRequestLists: 'CharacterStateRequestListData[]' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IList<ICharacterStateRequestListData?> CharacterRequestLists
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionStateChannel: 'IntChannelData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IIntChannelData? ActionStateChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceReplicatedPoseChannel: 'BoolChannelData' in Casablanca, 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		ForceReplicatedPoseChannelUnion ForceReplicatedPoseChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReplicatedUpdateDisabled: 'BoolChannelData' in Casablanca, Walrus, 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		ReplicatedUpdateDisabledUnion ReplicatedUpdateDisabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OldPhysicsEmulator: 'OldPhysicsEmulatorData' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// Default: { ActionStateChannel: null, SupportedChannel: null, DistanceToGroundChannel: null, MaxSpeedChannel: null, IsSprintingChannel: null, CurrentPoseChannel: null, ChangingToPoseChannel: null, GroundNormalChannel: null, GroundMaterialChannel: null, EyePositionChannel: null } in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IOldPhysicsEmulatorData OldPhysicsEmulator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportInfo: 'SupportInfo' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { SupportedChannel: null, DistanceToGroundChannel: null, GroundNormalChannel: null, GroundVelocityChannel: null } in Casablanca, { GroundMaterialChannel: null, GroundVelocityChannel: null, SupportedChannel: null, DistanceToGroundChannel: null, GroundNormalChannel: null } in Kingston.<br/>
		/// </remarks>
		ISupportInfo SupportInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AgilityData: 'CharacterStateAgilityData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { ConfigurationIndexChannel: null } in Casablanca.<br/>
		/// </remarks>
		ICharacterStateAgilityData AgilityData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseGameDefinedStateMachine: 'Boolean' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		bool UseGameDefinedStateMachine
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PushSupportInfoToPhysics: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool PushSupportInfoToPhysics
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisualCorrectionChannels: 'CorrectionChannelsAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICorrectionChannelsAsset? VisualCorrectionChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpulseModifications: 'ImpulseModifierSettings' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IImpulseModifierSettings? ImpulseModifications
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimulationUpdateDisabled: 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicBoolChannelData? SimulationUpdateDisabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimplePlayerInput: 'InputToGameState[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IInputToGameState> SimplePlayerInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AirborneChannel: 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicBoolChannelData? AirborneChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredContactModeChannel: 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicIntChannelData? DesiredContactModeChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x066d1d30: 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicBoolChannelData? _field_0x066d1d30
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TerrainAndWaterChannels: 'TerrainAndWaterLevelChannelsAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ITerrainAndWaterLevelChannelsAsset? TerrainAndWaterChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocoPhaseChannel: 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicFloatChannelData? LocoPhaseChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SleepingChannels: 'SleepingChannelsAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ISleepingChannelsAsset? SleepingChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntChannelInput: 'InputToIntGameState[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<IInputToIntGameState> IntChannelInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
