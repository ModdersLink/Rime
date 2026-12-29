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
	/// PartitionTrackRootData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IPartitionTrackRootData :
		IAsset
	{
		/// <summary>
		/// The type of PartitionTrackRootData.Children, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ITimelineTrackData?&gt;: 'TimelineTrackData[]' from Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// IList&lt;ItimelineTrackData?&gt;: 'timelineTrackData[]' from Dingo.<br/>
		/// </remarks>
		public union ChildrenUnion(IList<ITimelineTrackData?>, IList<ItimelineTrackData?>);

		/// <remarks>
		/// Children: 'TimelineTrackData[]' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, 'timelineTrackData[]' in Dingo.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		ChildrenUnion Children
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
