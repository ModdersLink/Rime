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
	/// MotionMachineCheckStartVaultControllerData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IMotionMachineCheckStartVaultControllerData :
		IMotionMachineBaseControllerData
	{
		/// <remarks>
		/// DisallowedPhysicsStates: 'Int32[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<int> DisallowedPhysicsStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisallowedPoses: 'Int32[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<int> DisallowedPoses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightProperties: 'MotionMachineCheckStartVaultHeightProperties[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IMotionMachineCheckStartVaultHeightProperties> HeightProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateFrequency: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		int UpdateFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultGrabMinFallSpeed: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: -6.0 in Glacier.<br/>
		/// </remarks>
		float VaultGrabMinFallSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultGrabMinGroundDistance: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.5 in Glacier.<br/>
		/// </remarks>
		float VaultGrabMinGroundDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetectDistanceMovingVaultGrab: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 3.0 in Glacier.<br/>
		/// </remarks>
		float DetectDistanceMovingVaultGrab
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetectDistanceVaultGrab: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.5 in Glacier.<br/>
		/// </remarks>
		float DetectDistanceVaultGrab
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetectDistance: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 2.0 in Glacier.<br/>
		/// </remarks>
		float DetectDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetectDistanceMoving: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 2.5 in Glacier.<br/>
		/// </remarks>
		float DetectDistanceMoving
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InAirChannel: 'PublicBoolChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicBoolChannelRef InAirChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultRequestedChannel: 'PublicBoolChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicBoolChannelRef VaultRequestedChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrottleChannel: 'PublicFloatChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicFloatChannelRef ThrottleChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroundDistanceChannel: 'PublicFloatChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicFloatChannelRef GroundDistanceChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultStartAlignTransformChannel: 'PublicTransformChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicTransformChannelRef VaultStartAlignTransformChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InWaterChannel: 'PublicBoolChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicBoolChannelRef InWaterChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsStateChannel: 'PublicIntChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicIntChannelRef PhysicsStateChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultEndFollowOffsetXChannel: 'PublicFloatChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicFloatChannelRef VaultEndFollowOffsetXChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterTransform: 'PublicTransformChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicTransformChannelRef CharacterTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchChannel: 'PublicFloatChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicFloatChannelRef PitchChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultEndFollowOffsetYChannel: 'PublicFloatChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicFloatChannelRef VaultEndFollowOffsetYChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultStartHeightChannel: 'PublicFloatChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicFloatChannelRef VaultStartHeightChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultEndHeightChannel: 'PublicFloatChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicFloatChannelRef VaultEndHeightChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VelocityChannel: 'PublicVec3ChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicVec3ChannelRef VelocityChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartVaultChannel: 'PublicBoolChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicBoolChannelRef StartVaultChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultEndFollowOffsetZChannel: 'PublicFloatChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicFloatChannelRef VaultEndFollowOffsetZChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintChannel: 'PublicBoolChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicBoolChannelRef SprintChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultTypeChannel: 'PublicIntChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicIntChannelRef VaultTypeChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoVault: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool AutoVault
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequireInputRelease: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool RequireInputRelease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
