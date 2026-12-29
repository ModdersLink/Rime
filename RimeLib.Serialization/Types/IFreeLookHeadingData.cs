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
	/// FreeLookHeadingData, declared in Contact, DAI, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact, DAI, NFS12.<br/>
	/// </remarks>
	public interface IFreeLookHeadingData
	{
		/// <summary>
		/// The type of FreeLookHeadingData.HeadingControl, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Contact, DAI.<br/>
		/// EntryInputActionEnum: 'EntryInputActionEnum' from NFS12.<br/>
		/// </remarks>
		public union HeadingControlUnion(int, EntryInputActionEnum);

		/// <remarks>
		/// HeadingControl: 'Int32' in Contact, DAI, 'EntryInputActionEnum' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, none in NFS12.<br/>
		/// Default: -1921408025 in Contact, DAI, 4 in NFS12.<br/>
		/// </remarks>
		HeadingControlUnion HeadingControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeadingControlRaw: 'InputActionsData' in Contact, DAI, NFS12.<br/>
		/// Flags: none in Contact, DAI, NFS12.<br/>
		/// </remarks>
		IInputActionsData? HeadingControlRaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeadingDeadZone: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.1 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float HeadingDeadZone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookHeadingAcceleration: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 30.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float FreeLookHeadingAcceleration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookHeadingDeceleration: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 45.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float FreeLookHeadingDeceleration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookHeadingMaxSpeed: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 5.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float FreeLookHeadingMaxSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookHeadingAutoSteerFadeIn: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 1.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float FreeLookHeadingAutoSteerFadeIn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookHeadingAutoSteerMinSpeed: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float FreeLookHeadingAutoSteerMinSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookHeadingAutoSteerMaxSpeed: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 5.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float FreeLookHeadingAutoSteerMaxSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookHeadingAutoSteerFactor: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 1.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float FreeLookHeadingAutoSteerFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookHeadingDeltaSlop: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 12.5 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float FreeLookHeadingDeltaSlop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookHeadingDeltaSlopTime: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.5 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float FreeLookHeadingDeltaSlopTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FreeLookHeadingAnchorRelative: 'Boolean' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: false in Contact, DAI, NFS12.<br/>
		/// </remarks>
		bool FreeLookHeadingAnchorRelative
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
