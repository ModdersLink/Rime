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
	/// FreeLookControllerData, declared in Contact, DAI, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, NFS12.<br/>
	/// </remarks>
	public interface IFreeLookControllerData :
		ICinebotControllerData
	{
		/// <remarks>
		/// CollisionArm: 'CinebotSprungArmData' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable in Contact, DAI, none in NFS12.<br/>
		/// Default: { Minimum: 0.01, Maximum: 1.0, SoftZone: 1.0, HardZone: 0.0, PushSpring: 30.0, PushDamper: 1.0, PushTimer: 1.0, ReturnSpring: 30.0, ReturnDamper: 1.0, ReturnTimer: 1.0, Velocity: 3.0, DA3Control: true } in Contact, DAI, { Minimum: 0.01, Maximum: 1.0, SoftZone: 1.0, HardZone: 0.0, PushSpring: 30.0, PushDamper: 1.0, PushTimer: 1.0, ReturnSpring: 30.0, ReturnDamper: 1.0, ReturnTimer: 1.0 } in NFS12.<br/>
		/// </remarks>
		ICinebotSprungArmData CollisionArm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TopTransposer: 'CinebotTransposerData' in Contact, DAI, NFS12.<br/>
		/// Flags: none in Contact, DAI, NFS12.<br/>
		/// </remarks>
		ICinebotTransposerData? TopTransposer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CenterTransposer: 'CinebotTransposerData' in Contact, DAI, NFS12.<br/>
		/// Flags: none in Contact, DAI, NFS12.<br/>
		/// </remarks>
		ICinebotTransposerData? CenterTransposer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BottomTransposer: 'CinebotTransposerData' in Contact, DAI, NFS12.<br/>
		/// Flags: none in Contact, DAI, NFS12.<br/>
		/// </remarks>
		ICinebotTransposerData? BottomTransposer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TopComposer: 'CinebotComposerData' in Contact, DAI, NFS12.<br/>
		/// Flags: none in Contact, DAI, NFS12.<br/>
		/// </remarks>
		ICinebotComposerData? TopComposer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CenterComposer: 'CinebotComposerData' in Contact, DAI, NFS12.<br/>
		/// Flags: none in Contact, DAI, NFS12.<br/>
		/// </remarks>
		ICinebotComposerData? CenterComposer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BottomComposer: 'CinebotComposerData' in Contact, DAI, NFS12.<br/>
		/// Flags: none in Contact, DAI, NFS12.<br/>
		/// </remarks>
		ICinebotComposerData? BottomComposer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SplineTension: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.8 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float SplineTension
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLook: 'FreeLookData' in Contact, DAI, NFS12.<br/>
		/// Flags: none in Contact, DAI, NFS12.<br/>
		/// Default: { FreeLookResetTime: 3.0, RecenterTime: 1.0, Heading: { HeadingControl: -1921408025, HeadingControlRaw: null, HeadingDeadZone: 0.1, FreeLookHeadingAcceleration: 30.0, FreeLookHeadingDeceleration: 45.0, FreeLookHeadingMaxSpeed: 5.0, FreeLookHeadingAutoSteerFadeIn: 1.0, FreeLookHeadingAutoSteerMinSpeed: 0.0, FreeLookHeadingAutoSteerMaxSpeed: 5.0, FreeLookHeadingAutoSteerFactor: 1.0, FreeLookHeadingDeltaSlop: 12.5, FreeLookHeadingDeltaSlopTime: 0.5, FreeLookHeadingAnchorRelative: false }, Lerp: { LerpControl: -754024050, LerpControlRaw: null, LerpDeadZone: 0.2, LerpFallOff: 0.1, LerpRecenterFallOff: 0.1, LerpCenterPosition: 0.5, FreeLookLerpAcceleration: 0.25, FreeLookLerpDeceleration: 0.25, FreeLookLerpMaxSpeed: 0.03, FreeLookLerpResetAcceleration: 0.3, FreeLookLerpResetMaxSpeed: 0.2, OverrideCenterPosition: false }, EnableFreeLookControls: true } in Contact, DAI, { RecenterTime: 1.0, FreeLookResetTime: 3.0, Lerp: { LerpControl: 5, LerpControlRaw: null, LerpDeadZone: 0.2, LerpFallOff: 0.1, LerpRecenterFallOff: 0.1, FreeLookLerpResetMaxSpeed: 0.2, LerpCenterPosition: 0.5, FreeLookLerpAcceleration: 0.25, FreeLookLerpDeceleration: 0.25, FreeLookLerpMaxSpeed: 0.03, FreeLookLerpResetAcceleration: 0.3, OverrideCenterPosition: false }, Heading: { HeadingControl: 4, HeadingControlRaw: null, HeadingDeadZone: 0.1, FreeLookHeadingAcceleration: 30.0, FreeLookHeadingDeceleration: 45.0, FreeLookHeadingMaxSpeed: 5.0, FreeLookHeadingAutoSteerFadeIn: 1.0, FreeLookHeadingAutoSteerMinSpeed: 0.0, FreeLookHeadingAutoSteerMaxSpeed: 5.0, FreeLookHeadingAutoSteerFactor: 1.0, FreeLookHeadingDeltaSlop: 12.5, FreeLookHeadingDeltaSlopTime: 0.5, FreeLookHeadingAnchorRelative: false }, EnableFreeLookControls: true } in NFS12.<br/>
		/// </remarks>
		IFreeLookData FreeLook
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionData: 'CinebotCollisionData' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		ICinebotCollisionData? CollisionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Collision: 'FreeLookCollisionData' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable in Contact, DAI, none in NFS12.<br/>
		/// Default: { Buffer: 0.0, BufferSpring: 1.0, BufferDamper: 10.0, Enabled: true } in Contact, DAI, { Buffer: 0.0, BufferDamper: 10.0, BufferSpring: 1.0, Enabled: true } in NFS12.<br/>
		/// </remarks>
		IFreeLookCollisionData Collision
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableCollision: 'Boolean' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: true in Contact, DAI.<br/>
		/// </remarks>
		bool EnableCollision
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
