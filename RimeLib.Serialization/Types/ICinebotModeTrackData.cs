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
	/// CinebotModeTrackData, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface ICinebotModeTrackData :
		ICameraTrackBaseData
	{
		/// <remarks>
		/// ModeData: 'CinebotModeData' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		ICinebotModeData? ModeData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Children: 'TimelineTrackData[]' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		IList<ITimelineTrackData?> Children
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DofTrack: 'DofTrackData' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		IDofTrackData? DofTrack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
