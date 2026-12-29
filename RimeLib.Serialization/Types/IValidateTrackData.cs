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
	/// ValidateTrackData, declared in Contact, Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Incom, Walrus.<br/>
	/// </remarks>
	public interface IValidateTrackData :
		ITimelineTrackData
	{
		/// <remarks>
		/// Children: 'TimelineTrackData[]' in Contact, Incom, Walrus.<br/>
		/// Flags: none in Contact, Incom, Walrus.<br/>
		/// </remarks>
		IList<ITimelineTrackData?> Children
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecordedData: 'GroupTrackRootData' in Contact, Incom, Walrus.<br/>
		/// Flags: none in Contact, Incom, Walrus.<br/>
		/// </remarks>
		IGroupTrackRootData? RecordedData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
