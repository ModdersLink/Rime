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
	/// CharacterStateApplyRotationControllerData, declared in Casablanca, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston.<br/>
	/// </remarks>
	public interface ICharacterStateApplyRotationControllerData :
		ICharacterStateBaseControllerData
	{
		/// <summary>
		/// The type of CharacterStateApplyRotationControllerData.Yaw, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union YawUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateApplyRotationControllerData.YawRotationScale, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union YawRotationScaleUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateApplyRotationControllerData.DeltaYaw, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union DeltaYawUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateApplyRotationControllerData.Pitch, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union PitchUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateApplyRotationControllerData.PitchRotationScale, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union PitchRotationScaleUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateApplyRotationControllerData.DeltaPitch, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union DeltaPitchUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateApplyRotationControllerData.Roll, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union RollUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateApplyRotationControllerData.RollRotationScale, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union RollRotationScaleUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateApplyRotationControllerData.DeltaRoll, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union DeltaRollUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateApplyRotationControllerData.CurrentTransform, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITransformChannelData?: 'TransformChannelData' from Casablanca.<br/>
		/// IPublicTransformChannelRef: 'PublicTransformChannelRef' from Kingston.<br/>
		/// </remarks>
		public union CurrentTransformUnion(ITransformChannelData?, IPublicTransformChannelRef);

		/// <summary>
		/// The type of CharacterStateApplyRotationControllerData.AngularVelocity, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3ChannelData?: 'Vec3ChannelData' from Casablanca.<br/>
		/// IPublicVec3ChannelRef: 'PublicVec3ChannelRef' from Kingston.<br/>
		/// </remarks>
		public union AngularVelocityUnion(IVec3ChannelData?, IPublicVec3ChannelRef);

		/// <remarks>
		/// RotationSpeedYaw: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 2.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float RotationSpeedYaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotationSpeedPitch: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 2.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float RotationSpeedPitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotationSpeedRoll: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 2.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float RotationSpeedRoll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeltaYawSpeedScale: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 1.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float DeltaYawSpeedScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeltaPitchSpeedScale: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 1.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float DeltaPitchSpeedScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeltaRollSpeedScale: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 1.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float DeltaRollSpeedScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Yaw: 'FloatChannelData' in Casablanca, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		YawUnion Yaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawRotationScale: 'FloatChannelData' in Casablanca, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		YawRotationScaleUnion YawRotationScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeltaYaw: 'FloatChannelData' in Casablanca, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		DeltaYawUnion DeltaYaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pitch: 'FloatChannelData' in Casablanca, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		PitchUnion Pitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchRotationScale: 'FloatChannelData' in Casablanca, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		PitchRotationScaleUnion PitchRotationScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeltaPitch: 'FloatChannelData' in Casablanca, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		DeltaPitchUnion DeltaPitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Roll: 'FloatChannelData' in Casablanca, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		RollUnion Roll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RollRotationScale: 'FloatChannelData' in Casablanca, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		RollRotationScaleUnion RollRotationScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeltaRoll: 'FloatChannelData' in Casablanca, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		DeltaRollUnion DeltaRoll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentTransform: 'TransformChannelData' in Casablanca, 'PublicTransformChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		CurrentTransformUnion CurrentTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngularVelocity: 'Vec3ChannelData' in Casablanca, 'PublicVec3ChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		AngularVelocityUnion AngularVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AntController: 'AntRef' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca.<br/>
		/// </remarks>
		new IAntRef AntController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReorientUp: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool ReorientUp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
