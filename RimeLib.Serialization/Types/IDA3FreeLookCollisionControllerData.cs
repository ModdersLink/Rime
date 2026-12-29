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
	/// DA3FreeLookCollisionControllerData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IDA3FreeLookCollisionControllerData :
		IDA3CinebotControllerData
	{
		/// <remarks>
		/// CollisionArm: 'CinebotSprungArmData' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { Minimum: 0.01, Maximum: 1.0, SoftZone: 1.0, HardZone: 0.0, PushSpring: 30.0, PushDamper: 1.0, PushTimer: 1.0, ReturnSpring: 30.0, ReturnDamper: 1.0, ReturnTimer: 1.0, Velocity: 3.0, DA3Control: true } in DAI.<br/>
		/// </remarks>
		ICinebotSprungArmData CollisionArm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionData: 'CinebotCollisionData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ICinebotCollisionData? CollisionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Buffer: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0.0 in DAI.<br/>
		/// </remarks>
		float Buffer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BufferSpring: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 1.0 in DAI.<br/>
		/// </remarks>
		float BufferSpring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BufferDamper: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 10.0 in DAI.<br/>
		/// </remarks>
		float BufferDamper
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
