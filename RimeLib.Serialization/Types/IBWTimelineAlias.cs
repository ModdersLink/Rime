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
	/// BWTimelineAlias, declared in Beyond, Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Morrison.<br/>
	/// </remarks>
	public interface IBWTimelineAlias :
		IBWTimelineBase
	{
		/// <remarks>
		/// DefaultTimeline: 'BWTimelineReference' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Timeline: null } in Morrison.<br/>
		/// </remarks>
		IBWTimelineReference DefaultTimeline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreResolveFailure: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool IgnoreResolveFailure
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
