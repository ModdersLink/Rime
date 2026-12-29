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
	/// FreeLookData, declared in Contact, DAI, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact, DAI, NFS12.<br/>
	/// </remarks>
	public interface IFreeLookData
	{
		/// <remarks>
		/// FreeLookResetTime: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 3.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float FreeLookResetTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecenterTime: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 1.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float RecenterTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Heading: 'FreeLookHeadingData' in Contact, DAI, NFS12.<br/>
		/// Flags: none in Contact, DAI, NFS12.<br/>
		/// Default: { HeadingControl: -1921408025, HeadingControlRaw: null, HeadingDeadZone: 0.1, FreeLookHeadingAcceleration: 30.0, FreeLookHeadingDeceleration: 45.0, FreeLookHeadingMaxSpeed: 5.0, FreeLookHeadingAutoSteerFadeIn: 1.0, FreeLookHeadingAutoSteerMinSpeed: 0.0, FreeLookHeadingAutoSteerMaxSpeed: 5.0, FreeLookHeadingAutoSteerFactor: 1.0, FreeLookHeadingDeltaSlop: 12.5, FreeLookHeadingDeltaSlopTime: 0.5, FreeLookHeadingAnchorRelative: false } in Contact, DAI, { HeadingControl: 4, HeadingControlRaw: null, HeadingDeadZone: 0.1, FreeLookHeadingAcceleration: 30.0, FreeLookHeadingDeceleration: 45.0, FreeLookHeadingMaxSpeed: 5.0, FreeLookHeadingAutoSteerFadeIn: 1.0, FreeLookHeadingAutoSteerMinSpeed: 0.0, FreeLookHeadingAutoSteerMaxSpeed: 5.0, FreeLookHeadingAutoSteerFactor: 1.0, FreeLookHeadingDeltaSlop: 12.5, FreeLookHeadingDeltaSlopTime: 0.5, FreeLookHeadingAnchorRelative: false } in NFS12.<br/>
		/// </remarks>
		IFreeLookHeadingData Heading
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Lerp: 'FreeLookLerpData' in Contact, DAI, NFS12.<br/>
		/// Flags: none in Contact, DAI, NFS12.<br/>
		/// Default: { LerpControl: -754024050, LerpControlRaw: null, LerpDeadZone: 0.2, LerpFallOff: 0.1, LerpRecenterFallOff: 0.1, LerpCenterPosition: 0.5, FreeLookLerpAcceleration: 0.25, FreeLookLerpDeceleration: 0.25, FreeLookLerpMaxSpeed: 0.03, FreeLookLerpResetAcceleration: 0.3, FreeLookLerpResetMaxSpeed: 0.2, OverrideCenterPosition: false } in Contact, DAI, { LerpControl: 5, LerpControlRaw: null, LerpDeadZone: 0.2, LerpFallOff: 0.1, LerpRecenterFallOff: 0.1, FreeLookLerpResetMaxSpeed: 0.2, LerpCenterPosition: 0.5, FreeLookLerpAcceleration: 0.25, FreeLookLerpDeceleration: 0.25, FreeLookLerpMaxSpeed: 0.03, FreeLookLerpResetAcceleration: 0.3, OverrideCenterPosition: false } in NFS12.<br/>
		/// </remarks>
		IFreeLookLerpData Lerp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableFreeLookControls: 'Boolean' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: true in Contact, DAI, NFS12.<br/>
		/// </remarks>
		bool EnableFreeLookControls
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
