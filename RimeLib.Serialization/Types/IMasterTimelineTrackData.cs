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
	/// MasterTimelineTrackData, declared in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IMasterTimelineTrackData :
		ITimelineTrackData
	{
		/// <remarks>
		/// Keyframes: 'SlaveTimelineKeyframeData[]' in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<ISlaveTimelineKeyframeData?> Keyframes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Children: 'TimelineTrackData[]' in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<ITimelineTrackData?> Children
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
