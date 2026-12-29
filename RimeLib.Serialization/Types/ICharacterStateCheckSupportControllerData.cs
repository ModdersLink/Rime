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
	/// CharacterStateCheckSupportControllerData, declared in Casablanca, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICharacterStateCheckSupportControllerData :
		ICharacterStateBaseControllerData
	{
		/// <summary>
		/// The type of CharacterStateCheckSupportControllerData.CurrentMotionState, which differs between games.
		/// </summary>
		/// <remarks>
		/// IIntChannelData?: 'IntChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicIntChannelRef: 'PublicIntChannelRef' from Kingston.<br/>
		/// </remarks>
		public union CurrentMotionStateUnion(IIntChannelData?, IPublicIntChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckSupportControllerData.EnabledChannels, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IBoolChannelData?&gt;: 'BoolChannelData[]' from Casablanca, Walrus.<br/>
		/// IList&lt;IPublicBoolChannelRef&gt;: 'PublicBoolChannelRef[]' from Kingston.<br/>
		/// </remarks>
		public union EnabledChannelsUnion(IList<IBoolChannelData?>, IList<IPublicBoolChannelRef>);

		/// <summary>
		/// The type of CharacterStateCheckSupportControllerData.IsSupportedChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicBoolChannelRef: 'PublicBoolChannelRef' from Kingston.<br/>
		/// </remarks>
		public union IsSupportedChannelUnion(IBoolChannelData?, IPublicBoolChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckSupportControllerData.InWaterChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca, Walrus.<br/>
		/// IPublicBoolChannelRef: 'PublicBoolChannelRef' from Kingston.<br/>
		/// </remarks>
		public union InWaterChannelUnion(IBoolChannelData?, IPublicBoolChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckSupportControllerData.DistanceToWaterSurfaceChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union DistanceToWaterSurfaceChannelUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckSupportControllerData.WaterSurfaceSpeedChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union WaterSurfaceSpeedChannelUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckSupportControllerData.IsSlidingChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicBoolChannelRef: 'PublicBoolChannelRef' from Kingston.<br/>
		/// </remarks>
		public union IsSlidingChannelUnion(IBoolChannelData?, IPublicBoolChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckSupportControllerData.IsCloseToGround, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicBoolChannelRef: 'PublicBoolChannelRef' from Kingston.<br/>
		/// </remarks>
		public union IsCloseToGroundUnion(IBoolChannelData?, IPublicBoolChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckSupportControllerData.IsFarFromGround, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca, Walrus.<br/>
		/// IPublicBoolChannelRef: 'PublicBoolChannelRef' from Kingston.<br/>
		/// </remarks>
		public union IsFarFromGroundUnion(IBoolChannelData?, IPublicBoolChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckSupportControllerData.SupportedNextFrameChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicBoolChannelRef: 'PublicBoolChannelRef' from Kingston.<br/>
		/// </remarks>
		public union SupportedNextFrameChannelUnion(IBoolChannelData?, IPublicBoolChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckSupportControllerData.DistanceFromGroundChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union DistanceFromGroundChannelUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckSupportControllerData.NormalChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3ChannelData?: 'Vec3ChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicVec3ChannelRef: 'PublicVec3ChannelRef' from Kingston.<br/>
		/// </remarks>
		public union NormalChannelUnion(IVec3ChannelData?, IPublicVec3ChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckSupportControllerData.GroundVelocityChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3ChannelData?: 'Vec3ChannelData' from Casablanca, Walrus.<br/>
		/// IPublicVec3ChannelRef: 'PublicVec3ChannelRef' from Kingston.<br/>
		/// </remarks>
		public union GroundVelocityChannelUnion(IVec3ChannelData?, IPublicVec3ChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckSupportControllerData.Position, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITransformChannelData?: 'TransformChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicTransformChannelRef: 'PublicTransformChannelRef' from Kingston.<br/>
		/// </remarks>
		public union PositionUnion(ITransformChannelData?, IPublicTransformChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckSupportControllerData.CurrentVelocity, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3ChannelData?: 'Vec3ChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicVec3ChannelRef: 'PublicVec3ChannelRef' from Kingston.<br/>
		/// </remarks>
		public union CurrentVelocityUnion(IVec3ChannelData?, IPublicVec3ChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckSupportControllerData.ThrottleInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union ThrottleInputUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckSupportControllerData.StrafeInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union StrafeInputUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckSupportControllerData.GroundMaterialChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IIntChannelData?: 'IntChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicIntChannelRef: 'PublicIntChannelRef' from Kingston.<br/>
		/// </remarks>
		public union GroundMaterialChannelUnion(IIntChannelData?, IPublicIntChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckSupportControllerData.GroundSoundMaterialId, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union GroundSoundMaterialIdUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <remarks>
		/// CurrentMotionState: 'IntChannelData' in Casablanca, Incom, Walrus, 'PublicIntChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		CurrentMotionStateUnion CurrentMotionState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClosestPointCheckRadius: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 0.3 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float ClosestPointCheckRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClosestPointCheckOffset: 'Vec3' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { x: 0.0, y: 0.2, z: 0.0 } in Casablanca, Incom, Walrus, { X: 0.0, Y: 0.2, Z: 0.0 } in Kingston.<br/>
		/// </remarks>
		IVec3 ClosestPointCheckOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClosestPointMaxXZVelocity: 'Float32' in Casablanca, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Walrus.<br/>
		/// Default: 0.0 in Casablanca, Walrus.<br/>
		/// </remarks>
		float ClosestPointMaxXZVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnGroundActionStateIndex: 'Int32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 1 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		int OnGroundActionStateIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlidingActionStateIndex: 'Int32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 2 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		int SlidingActionStateIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StepHeightValue: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 0.45 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float StepHeightValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovingStepHeightValue: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 0.45 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float MovingStepHeightValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CloseToGroundThreshold: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 0.3 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float CloseToGroundThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FarFromGroundThreshold: 'Float32' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: 50.0 in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		float FarFromGroundThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnterSwimStateDepth: 'Float32' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: 1.0 in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		float EnterSwimStateDepth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExitSwimStateDepth: 'Float32' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: 0.75 in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		float ExitSwimStateDepth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckSupportRaycastCollisionLayer: 'RigidBodyCollisionLayer' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 14 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		RigidBodyCollisionLayer CheckSupportRaycastCollisionLayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckSupportRaycastCountMoving: 'Int32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 3 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		int CheckSupportRaycastCountMoving
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckSupportLookaheadDistance: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 0.65 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float CheckSupportLookaheadDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RayStartHeightOnGround: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 1.2 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float RayStartHeightOnGround
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RayEndHeightOnGround: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: -1.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float RayEndHeightOnGround
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriangleRayStartHeight: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 0.1 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float TriangleRayStartHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriangleRayEndHeight: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: -0.1 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float TriangleRayEndHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RayStartHeightInAir: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 1.2 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float RayStartHeightInAir
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RayEndHeightInAir: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: -4.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float RayEndHeightInAir
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedForMovingRayCasts: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 1.9 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float SpeedForMovingRayCasts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicalRadius: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 0.3 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float PhysicalRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlideAngle: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 45.0 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float SlideAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnabledChannels: 'BoolChannelData[]' in Casablanca, Walrus, 'PublicBoolChannelRef[]' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		EnabledChannelsUnion EnabledChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsSupportedChannel: 'BoolChannelData' in Casablanca, Incom, Walrus, 'PublicBoolChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		IsSupportedChannelUnion IsSupportedChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InWaterChannel: 'BoolChannelData' in Casablanca, Walrus, 'PublicBoolChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		InWaterChannelUnion InWaterChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceToWaterSurfaceChannel: 'FloatChannelData' in Casablanca, Walrus, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		DistanceToWaterSurfaceChannelUnion DistanceToWaterSurfaceChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaterSurfaceSpeedChannel: 'FloatChannelData' in Casablanca, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		WaterSurfaceSpeedChannelUnion WaterSurfaceSpeedChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsSlidingChannel: 'BoolChannelData' in Casablanca, Incom, Walrus, 'PublicBoolChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		IsSlidingChannelUnion IsSlidingChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsCloseToGround: 'BoolChannelData' in Casablanca, Incom, Walrus, 'PublicBoolChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		IsCloseToGroundUnion IsCloseToGround
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsFarFromGround: 'BoolChannelData' in Casablanca, Walrus, 'PublicBoolChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		IsFarFromGroundUnion IsFarFromGround
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportedNextFrameChannel: 'BoolChannelData' in Casablanca, Incom, Walrus, 'PublicBoolChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		SupportedNextFrameChannelUnion SupportedNextFrameChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceFromGroundChannel: 'FloatChannelData' in Casablanca, Incom, Walrus, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		DistanceFromGroundChannelUnion DistanceFromGroundChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NormalChannel: 'Vec3ChannelData' in Casablanca, Incom, Walrus, 'PublicVec3ChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		NormalChannelUnion NormalChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroundVelocityChannel: 'Vec3ChannelData' in Casablanca, Walrus, 'PublicVec3ChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		GroundVelocityChannelUnion GroundVelocityChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StepHeight: 'FloatChannelData' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IFloatChannelData? StepHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Position: 'TransformChannelData' in Casablanca, Incom, Walrus, 'PublicTransformChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		PositionUnion Position
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentVelocity: 'Vec3ChannelData' in Casablanca, Incom, Walrus, 'PublicVec3ChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		CurrentVelocityUnion CurrentVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrottleInput: 'FloatChannelData' in Casablanca, Incom, Walrus, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		ThrottleInputUnion ThrottleInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrafeInput: 'FloatChannelData' in Casablanca, Incom, Walrus, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		StrafeInputUnion StrafeInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroundMaterialChannel: 'IntChannelData' in Casablanca, Incom, Walrus, 'PublicIntChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		GroundMaterialChannelUnion GroundMaterialChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroundSoundMaterialId: 'FloatChannelData' in Casablanca, Incom, Walrus, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		GroundSoundMaterialIdUnion GroundSoundMaterialId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AntController: 'AntRef' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable in Casablanca, Incom, Walrus.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		new IAntRef AntController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableClosestPointCheck: 'Boolean' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool EnableClosestPointCheck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableHeightDiffProjectionInOnGroundState: 'Boolean' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool EnableHeightDiffProjectionInOnGroundState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableHeightDiffProjectionInSlidingState: 'Boolean' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool EnableHeightDiffProjectionInSlidingState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableHeightDiffProjectionInOtherStates: 'Boolean' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool EnableHeightDiffProjectionInOtherStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RejectCharacters: 'Boolean' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool RejectCharacters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StanceProperties: 'CharacterStateCheckSupportStanceProperties[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<ICharacterStateCheckSupportStanceProperties> StanceProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stance: 'PublicIntChannelRef' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		IPublicIntChannelRef Stance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnGroundThreshold: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.05 in Kingston.<br/>
		/// </remarks>
		float OnGroundThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RaycastQueryPreset: 'PhysicsQueryPreset' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: -1980983591 in Kingston.<br/>
		/// </remarks>
		PhysicsQueryPreset RaycastQueryPreset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
