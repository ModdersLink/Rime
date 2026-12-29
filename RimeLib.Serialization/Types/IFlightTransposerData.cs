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
	/// FlightTransposerData, declared in Contact, DAI, NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, NFS12.<br/>
	/// </remarks>
	public interface IFlightTransposerData :
		ICinebotTransposerData
	{
		/// <summary>
		/// The type of FlightTransposerData.ThrottleControl, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Contact, DAI.<br/>
		/// EntryInputActionEnum: 'EntryInputActionEnum' from NFS12.<br/>
		/// </remarks>
		public union ThrottleControlUnion(int, EntryInputActionEnum);

		/// <summary>
		/// The type of FlightTransposerData.StrafeControl, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Contact, DAI.<br/>
		/// EntryInputActionEnum: 'EntryInputActionEnum' from NFS12.<br/>
		/// </remarks>
		public union StrafeControlUnion(int, EntryInputActionEnum);

		/// <remarks>
		/// ThrottleControl: 'Int32' in Contact, DAI, 'EntryInputActionEnum' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, none in NFS12.<br/>
		/// Default: -442021152 in Contact, DAI, 0 in NFS12.<br/>
		/// </remarks>
		ThrottleControlUnion ThrottleControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrottleMaxSpeed: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float ThrottleMaxSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrottleCurve: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 1.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float ThrottleCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrafeControl: 'Int32' in Contact, DAI, 'EntryInputActionEnum' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, none in NFS12.<br/>
		/// Default: 1077554143 in Contact, DAI, 1 in NFS12.<br/>
		/// </remarks>
		StrafeControlUnion StrafeControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrafeMaxSpeed: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 0.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float StrafeMaxSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrafeCurve: 'Float32' in Contact, DAI, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, NFS12.<br/>
		/// Default: 1.0 in Contact, DAI, NFS12.<br/>
		/// </remarks>
		float StrafeCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
