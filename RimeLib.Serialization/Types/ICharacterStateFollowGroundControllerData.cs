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
	/// CharacterStateFollowGroundControllerData, declared in Casablanca, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICharacterStateFollowGroundControllerData :
		ICharacterStateBaseControllerData
	{
		/// <summary>
		/// The type of CharacterStateFollowGroundControllerData.DistanceFromGround, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union DistanceFromGroundUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateFollowGroundControllerData.EnabledChannels, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IBoolChannelData?&gt;: 'BoolChannelData[]' from Casablanca, Walrus.<br/>
		/// IList&lt;IPublicBoolChannelRef&gt;: 'PublicBoolChannelRef[]' from Kingston.<br/>
		/// </remarks>
		public union EnabledChannelsUnion(IList<IBoolChannelData?>, IList<IPublicBoolChannelRef>);

		/// <summary>
		/// The type of CharacterStateFollowGroundControllerData.Acceleration, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3ChannelData?: 'Vec3ChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicVec3ChannelRef: 'PublicVec3ChannelRef' from Kingston.<br/>
		/// </remarks>
		public union AccelerationUnion(IVec3ChannelData?, IPublicVec3ChannelRef);

		/// <summary>
		/// The type of CharacterStateFollowGroundControllerData.Velocity, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3ChannelData?: 'Vec3ChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicVec3ChannelRef: 'PublicVec3ChannelRef' from Kingston.<br/>
		/// </remarks>
		public union VelocityUnion(IVec3ChannelData?, IPublicVec3ChannelRef);

		/// <summary>
		/// The type of CharacterStateFollowGroundControllerData.ThrottleInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union ThrottleInputUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateFollowGroundControllerData.StrafeInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union StrafeInputUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <remarks>
		/// CharacterSpringScaleFirstFrame: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 1.0 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float CharacterSpringScaleFirstFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterSpringScaleMovingUnderTerrain: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 0.3 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float CharacterSpringScaleMovingUnderTerrain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterSpringScaleMovingOverTerrain: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 0.3 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float CharacterSpringScaleMovingOverTerrain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterSpringScaleStill: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 0.8 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float CharacterSpringScaleStill
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FallWithGravityDistanceFromGround: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 0.8 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float FallWithGravityDistanceFromGround
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GravityWhenFalling: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: -9.82 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float GravityWhenFalling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetOffset: 'Float32' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: 0.0 in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		float TargetOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClampDistanceToGroundMin: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: -100.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float ClampDistanceToGroundMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClampDistanceToGroundMax: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 100.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float ClampDistanceToGroundMax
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
		/// EnabledChannels: 'BoolChannelData[]' in Casablanca, Walrus, 'PublicBoolChannelRef[]' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		EnabledChannelsUnion EnabledChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Acceleration: 'Vec3ChannelData' in Casablanca, Incom, Walrus, 'PublicVec3ChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		AccelerationUnion Acceleration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Velocity: 'Vec3ChannelData' in Casablanca, Incom, Walrus, 'PublicVec3ChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		VelocityUnion Velocity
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
		/// GroundNormal: 'PublicVec3ChannelRef' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		IPublicVec3ChannelRef GroundNormal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
