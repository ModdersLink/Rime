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
	/// ANTBoneAnimationTrackData, declared in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IANTBoneAnimationTrackData :
		ITimelineTrackData,
		ItimelineTrackData
	{
		/// <summary>
		/// The type of ANTBoneAnimationTrackData.BoneTracks, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ITimelineTrackData?&gt;: 'TimelineTrackData[]' from Beyond, Casablanca, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// IList&lt;ItimelineTrackData?&gt;: 'timelineTrackData[]' from Dingo.<br/>
		/// IList&lt;IANTBoneTrackData?&gt;: 'ANTBoneTrackData[]' from Havana.<br/>
		/// </remarks>
		public union BoneTracksUnion(IList<ITimelineTrackData?>, IList<ItimelineTrackData?>, IList<IANTBoneTrackData?>);

		/// <remarks>
		/// BoneTracks: 'TimelineTrackData[]' in Beyond, Casablanca, Contact, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, 'timelineTrackData[]' in Dingo, 'ANTBoneTrackData[]' in Havana.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		BoneTracksUnion BoneTracks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LayeredTransformTrack: 'LayeredTransformTrackData' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		ILayeredTransformTrackData? LayeredTransformTrack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AntEvalTrack: 'ANTEvalTrackData' in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Contact, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega, Tunguska, Walrus.<br/>
		/// </remarks>
		IANTEvalTrackData? AntEvalTrack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AntControlTrack: 'ANTControlTrackData' in Genesis, Havana, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Flags: none in Genesis, Havana, PVZGW2, Pamplona, Whiteshark.<br/>
		/// </remarks>
		IANTControlTrackData? AntControlTrack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Actor: 'AntRef' in Genesis, Havana, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Flags: Blittable in Genesis, Havana, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Genesis, Havana, PVZGW2, Pamplona, Whiteshark.<br/>
		/// </remarks>
		IAntRef Actor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
