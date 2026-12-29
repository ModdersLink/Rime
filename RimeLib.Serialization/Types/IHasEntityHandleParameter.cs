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
	/// HasEntityHandleParameter, declared in Dingo, Dingo_1.0.32.5, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC26.<br/>
	/// </remarks>
	public interface IHasEntityHandleParameter :
		IDataContainer
	{
		/// <summary>
		/// The type of HasEntityHandleParameter.timelineTrackData, which differs between games.
		/// </summary>
		/// <remarks>
		/// ItimelineTrackData?: 'timelineTrackData' from Dingo.<br/>
		/// ITimelineTrackData?: 'TimelineTrackData' from Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		public union timelineTrackDataUnion(ItimelineTrackData?, ITimelineTrackData?);

		/// <remarks>
		/// timelineTrackData: 'timelineTrackData' in Dingo, 'TimelineTrackData' in Dingo_1.0.32.5, FC26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		timelineTrackDataUnion timelineTrackData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// timelineTrackCondition: 'TimelineTrackExpressionCondition' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		ITimelineTrackExpressionCondition? timelineTrackCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
