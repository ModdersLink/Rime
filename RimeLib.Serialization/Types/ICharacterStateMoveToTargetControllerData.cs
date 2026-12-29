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
	/// CharacterStateMoveToTargetControllerData, declared in Casablanca, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICharacterStateMoveToTargetControllerData :
		ICharacterStateBaseControllerData
	{
		/// <summary>
		/// The type of CharacterStateMoveToTargetControllerData.SpeedInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union SpeedInputUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateMoveToTargetControllerData.TimeInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union TimeInputUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateMoveToTargetControllerData.TargetPositionInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3ChannelData?: 'Vec3ChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicVec3ChannelRef: 'PublicVec3ChannelRef' from Kingston.<br/>
		/// </remarks>
		public union TargetPositionInputUnion(IVec3ChannelData?, IPublicVec3ChannelRef);

		/// <summary>
		/// The type of CharacterStateMoveToTargetControllerData.TargetTransformInput, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITransformChannelData?: 'TransformChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicTransformChannelRef: 'PublicTransformChannelRef' from Kingston.<br/>
		/// </remarks>
		public union TargetTransformInputUnion(ITransformChannelData?, IPublicTransformChannelRef);

		/// <summary>
		/// The type of CharacterStateMoveToTargetControllerData.ReachedTargetOutput, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicBoolChannelRef: 'PublicBoolChannelRef' from Kingston.<br/>
		/// </remarks>
		public union ReachedTargetOutputUnion(IBoolChannelData?, IPublicBoolChannelRef);

		/// <summary>
		/// The type of CharacterStateMoveToTargetControllerData.PositionChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITransformChannelData?: 'TransformChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicTransformChannelRef: 'PublicTransformChannelRef' from Kingston.<br/>
		/// </remarks>
		public union PositionChannelUnion(ITransformChannelData?, IPublicTransformChannelRef);

		/// <summary>
		/// The type of CharacterStateMoveToTargetControllerData.VelocityChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3ChannelData?: 'Vec3ChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicVec3ChannelRef: 'PublicVec3ChannelRef' from Kingston.<br/>
		/// </remarks>
		public union VelocityChannelUnion(IVec3ChannelData?, IPublicVec3ChannelRef);

		/// <summary>
		/// The type of CharacterStateMoveToTargetControllerData.AccelerationChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3ChannelData?: 'Vec3ChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicVec3ChannelRef: 'PublicVec3ChannelRef' from Kingston.<br/>
		/// </remarks>
		public union AccelerationChannelUnion(IVec3ChannelData?, IPublicVec3ChannelRef);

		/// <remarks>
		/// MovementType: 'MoveToControllerType' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 0 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		MoveToControllerType MovementType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceTolerance: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 0.0 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float DistanceTolerance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Velocity: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 3.5 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float Velocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedInput: 'FloatChannelData' in Casablanca, Incom, Walrus, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		SpeedInputUnion SpeedInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToTarget: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 1.0 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float TimeToTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PauseTimeAfterMove: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 0.1 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float PauseTimeAfterMove
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlowDownFactorInPause: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 0.3 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float SlowDownFactorInPause
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeInput: 'FloatChannelData' in Casablanca, Incom, Walrus, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		TimeInputUnion TimeInput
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
		/// TargetPositionInput: 'Vec3ChannelData' in Casablanca, Incom, Walrus, 'PublicVec3ChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		TargetPositionInputUnion TargetPositionInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetTransformInput: 'TransformChannelData' in Casablanca, Incom, Walrus, 'PublicTransformChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		TargetTransformInputUnion TargetTransformInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReachedTargetOutput: 'BoolChannelData' in Casablanca, Incom, Walrus, 'PublicBoolChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		ReachedTargetOutputUnion ReachedTargetOutput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionChannel: 'TransformChannelData' in Casablanca, Incom, Walrus, 'PublicTransformChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		PositionChannelUnion PositionChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VelocityChannel: 'Vec3ChannelData' in Casablanca, Incom, Walrus, 'PublicVec3ChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		VelocityChannelUnion VelocityChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccelerationChannel: 'Vec3ChannelData' in Casablanca, Incom, Walrus, 'PublicVec3ChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		AccelerationChannelUnion AccelerationChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
