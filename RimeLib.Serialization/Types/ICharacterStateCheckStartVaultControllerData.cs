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
	/// CharacterStateCheckStartVaultControllerData, declared in Casablanca, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICharacterStateCheckStartVaultControllerData :
		ICharacterStateBaseControllerData
	{
		/// <summary>
		/// The type of CharacterStateCheckStartVaultControllerData.CharacterTransform, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITransformChannelData?: 'TransformChannelData' from Casablanca, Walrus.<br/>
		/// IPublicTransformChannelRef: 'PublicTransformChannelRef' from Kingston.<br/>
		/// </remarks>
		public union CharacterTransformUnion(ITransformChannelData?, IPublicTransformChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckStartVaultControllerData.VaultRequestedChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca, Walrus.<br/>
		/// IPublicBoolChannelRef: 'PublicBoolChannelRef' from Kingston.<br/>
		/// </remarks>
		public union VaultRequestedChannelUnion(IBoolChannelData?, IPublicBoolChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckStartVaultControllerData.ThrottleChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union ThrottleChannelUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckStartVaultControllerData.PitchChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union PitchChannelUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckStartVaultControllerData.GroundDistanceChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union GroundDistanceChannelUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckStartVaultControllerData.VelocityChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3ChannelData?: 'Vec3ChannelData' from Casablanca, Walrus.<br/>
		/// IPublicVec3ChannelRef: 'PublicVec3ChannelRef' from Kingston.<br/>
		/// </remarks>
		public union VelocityChannelUnion(IVec3ChannelData?, IPublicVec3ChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckStartVaultControllerData.InAirChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca, Walrus.<br/>
		/// IPublicBoolChannelRef: 'PublicBoolChannelRef' from Kingston.<br/>
		/// </remarks>
		public union InAirChannelUnion(IBoolChannelData?, IPublicBoolChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckStartVaultControllerData.InWaterChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca, Walrus.<br/>
		/// IPublicBoolChannelRef: 'PublicBoolChannelRef' from Kingston.<br/>
		/// </remarks>
		public union InWaterChannelUnion(IBoolChannelData?, IPublicBoolChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckStartVaultControllerData.SprintChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca, Walrus.<br/>
		/// IPublicBoolChannelRef: 'PublicBoolChannelRef' from Kingston.<br/>
		/// </remarks>
		public union SprintChannelUnion(IBoolChannelData?, IPublicBoolChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckStartVaultControllerData.StartVaultChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca, Walrus.<br/>
		/// IPublicBoolChannelRef: 'PublicBoolChannelRef' from Kingston.<br/>
		/// </remarks>
		public union StartVaultChannelUnion(IBoolChannelData?, IPublicBoolChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckStartVaultControllerData.VaultStartAlignTransformChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITransformChannelData?: 'TransformChannelData' from Casablanca, Walrus.<br/>
		/// IPublicTransformChannelRef: 'PublicTransformChannelRef' from Kingston.<br/>
		/// </remarks>
		public union VaultStartAlignTransformChannelUnion(ITransformChannelData?, IPublicTransformChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckStartVaultControllerData.VaultEndFollowOffsetXChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union VaultEndFollowOffsetXChannelUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckStartVaultControllerData.VaultEndFollowOffsetYChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union VaultEndFollowOffsetYChannelUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckStartVaultControllerData.VaultEndFollowOffsetZChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union VaultEndFollowOffsetZChannelUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckStartVaultControllerData.VaultTypeChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IIntChannelData?: 'IntChannelData' from Casablanca, Walrus.<br/>
		/// IPublicIntChannelRef: 'PublicIntChannelRef' from Kingston.<br/>
		/// </remarks>
		public union VaultTypeChannelUnion(IIntChannelData?, IPublicIntChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckStartVaultControllerData.PhysicsStateChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IIntChannelData?: 'IntChannelData' from Casablanca, Walrus.<br/>
		/// IPublicIntChannelRef: 'PublicIntChannelRef' from Kingston.<br/>
		/// </remarks>
		public union PhysicsStateChannelUnion(IIntChannelData?, IPublicIntChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckStartVaultControllerData.VaultStartHeightChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union VaultStartHeightChannelUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckStartVaultControllerData.VaultEndHeightChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union VaultEndHeightChannelUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateCheckStartVaultControllerData.HeightProperties, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ICheckStartVaultHeightProperties&gt;: 'CheckStartVaultHeightProperties[]' from Casablanca.<br/>
		/// IList&lt;IFBCheckStartVaultHeightProperties&gt;: 'FBCheckStartVaultHeightProperties[]' from Kingston.<br/>
		/// </remarks>
		public union HeightPropertiesUnion(IList<ICheckStartVaultHeightProperties>, IList<IFBCheckStartVaultHeightProperties>);

		/// <remarks>
		/// AntController: 'AntRef' in Casablanca, Walrus.<br/>
		/// Flags: Blittable in Casablanca, Walrus.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Walrus.<br/>
		/// </remarks>
		new IAntRef AntController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterTransform: 'TransformChannelData' in Casablanca, Walrus, 'PublicTransformChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		CharacterTransformUnion CharacterTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultRequestedChannel: 'BoolChannelData' in Casablanca, Walrus, 'PublicBoolChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		VaultRequestedChannelUnion VaultRequestedChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrottleChannel: 'FloatChannelData' in Casablanca, Walrus, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		ThrottleChannelUnion ThrottleChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchChannel: 'FloatChannelData' in Casablanca, Walrus, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		PitchChannelUnion PitchChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroundDistanceChannel: 'FloatChannelData' in Casablanca, Walrus, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		GroundDistanceChannelUnion GroundDistanceChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VelocityChannel: 'Vec3ChannelData' in Casablanca, Walrus, 'PublicVec3ChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		VelocityChannelUnion VelocityChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InAirChannel: 'BoolChannelData' in Casablanca, Walrus, 'PublicBoolChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		InAirChannelUnion InAirChannel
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
		/// SprintChannel: 'BoolChannelData' in Casablanca, Walrus, 'PublicBoolChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		SprintChannelUnion SprintChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartVaultChannel: 'BoolChannelData' in Casablanca, Walrus, 'PublicBoolChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		StartVaultChannelUnion StartVaultChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultStartAlignTransformChannel: 'TransformChannelData' in Casablanca, Walrus, 'PublicTransformChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		VaultStartAlignTransformChannelUnion VaultStartAlignTransformChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultEndFollowOffsetXChannel: 'FloatChannelData' in Casablanca, Walrus, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		VaultEndFollowOffsetXChannelUnion VaultEndFollowOffsetXChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultEndFollowOffsetYChannel: 'FloatChannelData' in Casablanca, Walrus, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		VaultEndFollowOffsetYChannelUnion VaultEndFollowOffsetYChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultEndFollowOffsetZChannel: 'FloatChannelData' in Casablanca, Walrus, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		VaultEndFollowOffsetZChannelUnion VaultEndFollowOffsetZChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultTypeChannel: 'IntChannelData' in Casablanca, Walrus, 'PublicIntChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		VaultTypeChannelUnion VaultTypeChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsStateChannel: 'IntChannelData' in Casablanca, Walrus, 'PublicIntChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		PhysicsStateChannelUnion PhysicsStateChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultStartHeightChannel: 'FloatChannelData' in Casablanca, Walrus, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		VaultStartHeightChannelUnion VaultStartHeightChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultEndHeightChannel: 'FloatChannelData' in Casablanca, Walrus, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		VaultEndHeightChannelUnion VaultEndHeightChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateFrequency: 'Int32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0 in Casablanca, Kingston.<br/>
		/// </remarks>
		int UpdateFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightProperties: 'CheckStartVaultHeightProperties[]' in Casablanca, 'FBCheckStartVaultHeightProperties[]' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		HeightPropertiesUnion HeightProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetectDistance: 'Float32' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: 2.0 in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		float DetectDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetectDistanceMoving: 'Float32' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: 2.5 in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		float DetectDistanceMoving
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetectDistanceVaultGrab: 'Float32' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: 1.5 in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		float DetectDistanceVaultGrab
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetectDistanceMovingVaultGrab: 'Float32' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: 3.0 in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		float DetectDistanceMovingVaultGrab
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultGrabMinGroundDistance: 'Float32' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: 1.5 in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		float VaultGrabMinGroundDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultGrabMinFallSpeed: 'Float32' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: -6.0 in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		float VaultGrabMinFallSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisallowedPoses: 'Int32[]' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		IList<int> DisallowedPoses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisallowedPhysicsStates: 'Int32[]' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		IList<int> DisallowedPhysicsStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoVault: 'Boolean' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: true in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		bool AutoVault
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequireInputRelease: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool RequireInputRelease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartHeightMax: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 1.55 in Walrus.<br/>
		/// </remarks>
		float StartHeightMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartHeightMin: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0.8 in Walrus.<br/>
		/// </remarks>
		float StartHeightMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxVaultHeight: 'Float32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 2.4 in Walrus.<br/>
		/// </remarks>
		float MaxVaultHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
