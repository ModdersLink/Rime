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
	/// UnboundTrackIdentifier, declared in Beyond, Excalibur, Kingston, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IUnboundTrackIdentifier :
		ITrackIdentifier,
		ITimelineGenericData
	{
		/// <remarks>
		/// TrackId: 'Guid' in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		Guid TrackId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
