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
	/// CharacterStateJetpackControllerData, declared in Casablanca, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICharacterStateJetpackControllerData :
		IAirControlCapableControllerData
	{
		/// <summary>
		/// The type of CharacterStateJetpackControllerData.CharacterTransform, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITransformChannelData?: 'TransformChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicTransformChannelRef: 'PublicTransformChannelRef' from Kingston.<br/>
		/// </remarks>
		public union CharacterTransformUnion(ITransformChannelData?, IPublicTransformChannelRef);

		/// <summary>
		/// The type of CharacterStateJetpackControllerData.CurrentVelocity, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3ChannelData?: 'Vec3ChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicVec3ChannelRef: 'PublicVec3ChannelRef' from Kingston.<br/>
		/// </remarks>
		public union CurrentVelocityUnion(IVec3ChannelData?, IPublicVec3ChannelRef);

		/// <summary>
		/// The type of CharacterStateJetpackControllerData.ThrustInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union ThrustInputUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateJetpackControllerData.ThrottleInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union ThrottleInputUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateJetpackControllerData.StrafeInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union StrafeInputUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateJetpackControllerData.IsOnGround, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicBoolChannelRef: 'PublicBoolChannelRef' from Kingston.<br/>
		/// </remarks>
		public union IsOnGroundUnion(IBoolChannelData?, IPublicBoolChannelRef);

		/// <summary>
		/// The type of CharacterStateJetpackControllerData.DistanceFromGround, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union DistanceFromGroundUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateJetpackControllerData.JetpackActive, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicBoolChannelRef: 'PublicBoolChannelRef' from Kingston.<br/>
		/// </remarks>
		public union JetpackActiveUnion(IBoolChannelData?, IPublicBoolChannelRef);

		/// <summary>
		/// The type of CharacterStateJetpackControllerData.JetpackFinished, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicBoolChannelRef: 'PublicBoolChannelRef' from Kingston.<br/>
		/// </remarks>
		public union JetpackFinishedUnion(IBoolChannelData?, IPublicBoolChannelRef);

		/// <summary>
		/// The type of CharacterStateJetpackControllerData.JetpackStateChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IIntChannelData?: 'IntChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicIntChannelRef: 'PublicIntChannelRef' from Kingston.<br/>
		/// </remarks>
		public union JetpackStateChannelUnion(IIntChannelData?, IPublicIntChannelRef);

		/// <summary>
		/// The type of CharacterStateJetpackControllerData.HeightLimitChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union HeightLimitChannelUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <remarks>
		/// MinActiveTime: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 10.0 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float MinActiveTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxActiveTime: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 10.0 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float MaxActiveTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinimumTimeBeforeLand: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 0.3 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float MinimumTimeBeforeLand
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetVelocityXZWhenLanding: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 6.0 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float TargetVelocityXZWhenLanding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BrakeThrustY: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 2.5 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float BrakeThrustY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BrakeThrustXZ: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 0.7 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float BrakeThrustXZ
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetVelocityXZWhenFlying: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 6.0 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float TargetVelocityXZWhenFlying
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetVelocityYWhenFlying: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: -8.0 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float TargetVelocityYWhenFlying
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHeightOverGround: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 27.0 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float MaxHeightOverGround
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterTransform: 'TransformChannelData' in Casablanca, Incom, Walrus, 'PublicTransformChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		CharacterTransformUnion CharacterTransform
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
		/// ThrustInput: 'FloatChannelData' in Casablanca, Incom, Walrus, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		ThrustInputUnion ThrustInput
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
		/// IsOnGround: 'BoolChannelData' in Casablanca, Incom, Walrus, 'PublicBoolChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		IsOnGroundUnion IsOnGround
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceFromGround: 'FloatChannelData' in Casablanca, Incom, Walrus, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		DistanceFromGroundUnion DistanceFromGround
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JetpackActive: 'BoolChannelData' in Casablanca, Incom, Walrus, 'PublicBoolChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		JetpackActiveUnion JetpackActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JetpackFinished: 'BoolChannelData' in Casablanca, Incom, Walrus, 'PublicBoolChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		JetpackFinishedUnion JetpackFinished
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JetpackStateChannel: 'IntChannelData' in Casablanca, Incom, Walrus, 'PublicIntChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		JetpackStateChannelUnion JetpackStateChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightLimitChannel: 'FloatChannelData' in Casablanca, Incom, Walrus, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		HeightLimitChannelUnion HeightLimitChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
