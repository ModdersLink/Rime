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
	/// EcsEventTrackData, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IEcsEventTrackData :
		ItimelineTrackData,
		ITimelineTrackData
	{
		/// <summary>
		/// The type of EcsEventTrackData.Keyframes, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IEcsEventTrackKeyframeData?&gt;: 'EcsEventTrackKeyframeData[]' from Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// IList&lt;ITimelineOverrideKeyframe?&gt;: 'TimelineOverrideKeyframe[]' from FC25, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union KeyframesUnion(IList<IEcsEventTrackKeyframeData?>, IList<ITimelineOverrideKeyframe?>);

		/// <summary>
		/// The type of EcsEventTrackData.ChildTracks, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ItimelineTrackData?&gt;: 'timelineTrackData[]' from Dingo.<br/>
		/// IList&lt;ITimelineTrackData?&gt;: 'TimelineTrackData[]' from Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union ChildTracksUnion(IList<ItimelineTrackData?>, IList<ITimelineTrackData?>);

		/// <remarks>
		/// EventAssetRef: 'TypeInfoRef' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { Asset: null, TypeInfo: null } in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, { TypeInfo: null, Asset: null } in Glacier.<br/>
		/// </remarks>
		ITypeInfoRef EventAssetRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Keyframes: 'EcsEventTrackKeyframeData[]' in Dingo, Dingo_1.0.32.5, FC26, 'TimelineOverrideKeyframe[]' in FC25, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		KeyframesUnion Keyframes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChildTracks: 'timelineTrackData[]' in Dingo, 'TimelineTrackData[]' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		ChildTracksUnion ChildTracks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultParameters: 'TimelineKeyBoxedValuePair[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<ITimelineKeyBoxedValuePair> DefaultParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EcsEntityLookupKey: 'Guid' in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// </remarks>
		Guid EcsEntityLookupKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
