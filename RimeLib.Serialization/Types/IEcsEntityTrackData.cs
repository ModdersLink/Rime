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
	/// EcsEntityTrackData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IEcsEntityTrackData :
		ITimelineScopedTrackData
	{
		/// <summary>
		/// The type of EcsEntityTrackData.ChildTracks, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ITimelineTrackData?&gt;: 'TimelineTrackData[]' from Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// IList&lt;ItimelineTrackData?&gt;: 'timelineTrackData[]' from Dingo.<br/>
		/// </remarks>
		public union ChildTracksUnion(IList<ITimelineTrackData?>, IList<ItimelineTrackData?>);

		/// <remarks>
		/// LinkedEcsEntityPath: 'EcsEntityPath' in Beyond, Excalibur, Madden25, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Madden25, Morrison.<br/>
		/// Default: { PathToPrefab: null, EntityId: "00000000-0000-0000-0000-000000000000", RootPrefab: "00000000-0000-0000-0000-000000000000" } in Beyond, Excalibur, Madden25, Morrison.<br/>
		/// </remarks>
		IEcsEntityPath LinkedEcsEntityPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChildTracks: 'TimelineTrackData[]' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, 'timelineTrackData[]' in Dingo.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		ChildTracksUnion ChildTracks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EcsEntityLookupKey: 'Guid' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier.<br/>
		/// </remarks>
		Guid EcsEntityLookupKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
