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
	/// BoxOfficeEventTrackData, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IBoxOfficeEventTrackData :
		ItimelineTrackData,
		ITimelineTrackData
	{
		/// <summary>
		/// The type of BoxOfficeEventTrackData.ParameterTracks, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ItimelineTrackData?&gt;: 'timelineTrackData[]' from Dingo.<br/>
		/// IList&lt;ITimelineTrackData?&gt;: 'TimelineTrackData[]' from Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		public union ParameterTracksUnion(IList<ItimelineTrackData?>, IList<ITimelineTrackData?>);

		/// <remarks>
		/// EventName: 'CString' in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Madden26, LayoutImmutable in FC25, Madden25, Roboto, Talladega.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5, FC26, Madden25, Roboto, Talladega.<br/>
		/// </remarks>
		string EventName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventSystem: 'BoxOfficeEventSystemDescription' in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IBoxOfficeEventSystemDescription? EventSystem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Keyframes: 'BoxOfficeEventKeyframe[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IBoxOfficeEventKeyframe?> Keyframes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostOfficeBox: 'CString' in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Madden26, LayoutImmutable in FC25, Madden25, Roboto, Talladega.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5, FC26, Madden25, Roboto, Talladega.<br/>
		/// </remarks>
		string PostOfficeBox
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParameterTracks: 'timelineTrackData[]' in Dingo, 'TimelineTrackData[]' in Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		ParameterTracksUnion ParameterTracks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventSystemId: 'UInt32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Roboto, Talladega.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC26, Madden25, Roboto, Talladega.<br/>
		/// </remarks>
		uint EventSystemId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventId: 'UInt32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Roboto, Talladega.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC26, Madden25, Roboto, Talladega.<br/>
		/// </remarks>
		uint EventId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireEventsOnSkip: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Roboto, Talladega.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC26, Madden25, Roboto, Talladega.<br/>
		/// </remarks>
		bool FireEventsOnSkip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
