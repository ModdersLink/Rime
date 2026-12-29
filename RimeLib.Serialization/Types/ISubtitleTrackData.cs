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
	/// SubtitleTrackData, declared in Incom, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Madden25, Madden26.<br/>
	/// </remarks>
	public interface ISubtitleTrackData :
		ITimelineTrackData
	{
		/// <remarks>
		/// Keyframes: 'SubtitleTrackKeyframe[]' in Incom, Madden25, Madden26.<br/>
		/// Flags: none in Incom, Madden25, Madden26.<br/>
		/// </remarks>
		IList<ISubtitleTrackKeyframe?> Keyframes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubtitleData: 'FootballSubtitleAsset' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFootballSubtitleAsset? SubtitleData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
