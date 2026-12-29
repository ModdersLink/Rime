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
	/// BWTimelineComponentTraceData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IBWTimelineComponentTraceData
	{
		/// <remarks>
		/// ActiveTimelines: 'BWExecutingTimelineTraceData[]' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IList<IBWExecutingTimelineTraceData> ActiveTimelines
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReactionTimelines: 'ReactionTimelineTraceData[]' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IList<IReactionTimelineTraceData> ReactionTimelines
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnabledOptions: 'BWTimelineOptionTraceData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IBWTimelineOptionTraceData> EnabledOptions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
