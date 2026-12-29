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
	/// MotionMachineSlidingControllerData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IMotionMachineSlidingControllerData :
		IMotionMachineBaseControllerData
	{
		/// <remarks>
		/// Friction: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.02 in Glacier.<br/>
		/// </remarks>
		float Friction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GravityScale: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.0 in Glacier.<br/>
		/// </remarks>
		float GravityScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorizontalInputScale: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.3 in Glacier.<br/>
		/// </remarks>
		float HorizontalInputScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterSpringScale: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.01 in Glacier.<br/>
		/// </remarks>
		float CharacterSpringScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterSpringScaleClampMax: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.1 in Glacier.<br/>
		/// </remarks>
		float CharacterSpringScaleClampMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gain: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.7 in Glacier.<br/>
		/// </remarks>
		float Gain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Velocity: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 3.5 in Glacier.<br/>
		/// </remarks>
		float Velocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotateWithYawStrength: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.0 in Glacier.<br/>
		/// </remarks>
		float RotateWithYawStrength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowedDistanceFromGround: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.4 in Glacier.<br/>
		/// </remarks>
		float AllowedDistanceFromGround
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterSpringScaleClampMin: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: -0.1 in Glacier.<br/>
		/// </remarks>
		float CharacterSpringScaleClampMin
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
		/// ThrottleInput: 'PublicFloatChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicFloatChannelRef ThrottleInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngularVelocityChannel: 'PublicVec3ChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicVec3ChannelRef AngularVelocityChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceFromGround: 'PublicFloatChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicFloatChannelRef DistanceFromGround
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NormalChannel: 'PublicVec3ChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicVec3ChannelRef NormalChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovementYawChannel: 'PublicFloatChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicFloatChannelRef MovementYawChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionChannel: 'PublicTransformChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicTransformChannelRef PositionChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccelerationChannel: 'PublicVec3ChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicVec3ChannelRef AccelerationChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrafeInput: 'PublicFloatChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicFloatChannelRef StrafeInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
