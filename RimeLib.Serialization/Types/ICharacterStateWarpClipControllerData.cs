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
	/// CharacterStateWarpClipControllerData, declared in Casablanca, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICharacterStateWarpClipControllerData :
		ICharacterStateBaseControllerData
	{
		/// <summary>
		/// The type of CharacterStateWarpClipControllerData.StaticBlendWeightTranslation, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3: 'Vec3' from Casablanca, Kingston, Walrus.<br/>
		/// float: 'Float32' from Incom.<br/>
		/// </remarks>
		public union StaticBlendWeightTranslationUnion(IVec3, float);

		/// <summary>
		/// The type of CharacterStateWarpClipControllerData.PositionChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITransformChannelData?: 'TransformChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicTransformChannelRef: 'PublicTransformChannelRef' from Kingston.<br/>
		/// </remarks>
		public union PositionChannelUnion(ITransformChannelData?, IPublicTransformChannelRef);

		/// <summary>
		/// The type of CharacterStateWarpClipControllerData.VelocityChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3ChannelData?: 'Vec3ChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicVec3ChannelRef: 'PublicVec3ChannelRef' from Kingston.<br/>
		/// </remarks>
		public union VelocityChannelUnion(IVec3ChannelData?, IPublicVec3ChannelRef);

		/// <summary>
		/// The type of CharacterStateWarpClipControllerData.AngularVelocityChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3ChannelData?: 'Vec3ChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicVec3ChannelRef: 'PublicVec3ChannelRef' from Kingston.<br/>
		/// </remarks>
		public union AngularVelocityChannelUnion(IVec3ChannelData?, IPublicVec3ChannelRef);

		/// <summary>
		/// The type of CharacterStateWarpClipControllerData.AccelerationChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3ChannelData?: 'Vec3ChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicVec3ChannelRef: 'PublicVec3ChannelRef' from Kingston.<br/>
		/// </remarks>
		public union AccelerationChannelUnion(IVec3ChannelData?, IPublicVec3ChannelRef);

		/// <summary>
		/// The type of CharacterStateWarpClipControllerData.RootMotionChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITransformChannelData?: 'TransformChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicTransformChannelRef: 'PublicTransformChannelRef' from Kingston.<br/>
		/// </remarks>
		public union RootMotionChannelUnion(ITransformChannelData?, IPublicTransformChannelRef);

		/// <summary>
		/// The type of CharacterStateWarpClipControllerData.ConnectChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITransformChannelData?: 'TransformChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicTransformChannelRef: 'PublicTransformChannelRef' from Kingston.<br/>
		/// </remarks>
		public union ConnectChannelUnion(ITransformChannelData?, IPublicTransformChannelRef);

		/// <summary>
		/// The type of CharacterStateWarpClipControllerData.HaveTargetChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicBoolChannelRef: 'PublicBoolChannelRef' from Kingston.<br/>
		/// </remarks>
		public union HaveTargetChannelUnion(IBoolChannelData?, IPublicBoolChannelRef);

		/// <summary>
		/// The type of CharacterStateWarpClipControllerData.WarpClipTargets, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IWarpClipTargetData&gt;: 'WarpClipTargetData[]' from Casablanca, Walrus.<br/>
		/// IList&lt;IWarpControllerWarpClipTargetData&gt;: 'WarpControllerWarpClipTargetData[]' from Kingston.<br/>
		/// </remarks>
		public union WarpClipTargetsUnion(IList<IWarpClipTargetData>, IList<IWarpControllerWarpClipTargetData>);

		/// <summary>
		/// The type of CharacterStateWarpClipControllerData.WeightsChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3ChannelData?: 'Vec3ChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicVec3ChannelRef: 'PublicVec3ChannelRef' from Kingston.<br/>
		/// </remarks>
		public union WeightsChannelUnion(IVec3ChannelData?, IPublicVec3ChannelRef);

		/// <summary>
		/// The type of CharacterStateWarpClipControllerData.BlendIndexChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IIntChannelData?: 'IntChannelData' from Casablanca, Walrus.<br/>
		/// IPublicIntChannelRef: 'PublicIntChannelRef' from Kingston.<br/>
		/// </remarks>
		public union BlendIndexChannelUnion(IIntChannelData?, IPublicIntChannelRef);

		/// <summary>
		/// The type of CharacterStateWarpClipControllerData.DynamicBlendWeightRotationChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union DynamicBlendWeightRotationChannelUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateWarpClipControllerData.DynamicBlendWeightTranslationChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3ChannelData?: 'Vec3ChannelData' from Casablanca, Walrus.<br/>
		/// IFloatChannelData?: 'FloatChannelData' from Incom.<br/>
		/// IPublicVec3ChannelRef: 'PublicVec3ChannelRef' from Kingston.<br/>
		/// </remarks>
		public union DynamicBlendWeightTranslationChannelUnion(IVec3ChannelData?, IFloatChannelData?, IPublicVec3ChannelRef);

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
		/// ExtendedClip: 'CharacterStateBaseControllerData' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		ICharacterStateBaseControllerData? ExtendedClip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticBlendWeightTranslation: 'Vec3' in Casablanca, Kingston, Walrus, 'Float32' in Incom.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable | LayoutImmutable in Incom.<br/>
		/// Default: { x: -1.0, y: -1.0, z: -1.0 } in Casablanca, Walrus, -1.0 in Incom, { X: -1.0, Y: -1.0, Z: -1.0 } in Kingston.<br/>
		/// </remarks>
		StaticBlendWeightTranslationUnion StaticBlendWeightTranslation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Weights: 'Vec3' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Casablanca, Incom, Walrus, { X: 1.0, Y: 1.0, Z: 1.0 } in Kingston.<br/>
		/// </remarks>
		IVec3 Weights
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalOffsetToTargetTransform: 'LinearTransform' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Incom, Walrus, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Kingston.<br/>
		/// </remarks>
		ILinearTransform LocalOffsetToTargetTransform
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
		/// AngularVelocityChannel: 'Vec3ChannelData' in Casablanca, Incom, Walrus, 'PublicVec3ChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		AngularVelocityChannelUnion AngularVelocityChannel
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

		/// <remarks>
		/// RootMotionChannel: 'TransformChannelData' in Casablanca, Incom, Walrus, 'PublicTransformChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		RootMotionChannelUnion RootMotionChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConnectChannel: 'TransformChannelData' in Casablanca, Incom, Walrus, 'PublicTransformChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		ConnectChannelUnion ConnectChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HaveTargetChannel: 'BoolChannelData' in Casablanca, Incom, Walrus, 'PublicBoolChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		HaveTargetChannelUnion HaveTargetChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WarpClipTargets: 'WarpClipTargetData[]' in Casablanca, Walrus, 'WarpControllerWarpClipTargetData[]' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		WarpClipTargetsUnion WarpClipTargets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticBlendWeight: 'Float32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 0.9 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float StaticBlendWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeightsChannel: 'Vec3ChannelData' in Casablanca, Incom, Walrus, 'PublicVec3ChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		WeightsChannelUnion WeightsChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendIndexChannel: 'IntChannelData' in Casablanca, Walrus, 'PublicIntChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		BlendIndexChannelUnion BlendIndexChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicBlendWeightRotationChannel: 'FloatChannelData' in Casablanca, Walrus, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		DynamicBlendWeightRotationChannelUnion DynamicBlendWeightRotationChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicBlendWeightTranslationChannel: 'Vec3ChannelData' in Casablanca, Walrus, 'FloatChannelData' in Incom, 'PublicVec3ChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		DynamicBlendWeightTranslationChannelUnion DynamicBlendWeightTranslationChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplaySubjectPose: 'Boolean' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: true in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool DisplaySubjectPose
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseLookAtTargetOrientation: 'Boolean' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool UseLookAtTargetOrientation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowPitchRotationInLookAtTarget: 'Boolean' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool AllowPitchRotationInLookAtTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseTargetTranslation: 'Boolean' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool UseTargetTranslation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowAdjustTranslationOppositeToAuthoredVelocity: 'Boolean' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool AllowAdjustTranslationOppositeToAuthoredVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseFractionPerFrame: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: true in Casablanca, Kingston.<br/>
		/// </remarks>
		bool UseFractionPerFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetConnectChannel: 'TransformChannelData' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		ITransformChannelData? TargetConnectChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicBlendWeightChannel: 'FloatChannelData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IFloatChannelData? DynamicBlendWeightChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseTargetRotation: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool UseTargetRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
