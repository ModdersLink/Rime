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
	/// RecordPropertyTrackBaseData, declared in Contact, Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Incom, Walrus.<br/>
	/// </remarks>
	public interface IRecordPropertyTrackBaseData :
		IPropertyReaderTrackBaseData
	{
		/// <remarks>
		/// Keyframes: 'TrimmingRangeKeyframe[]' in Contact, Incom, Walrus.<br/>
		/// Flags: none in Contact, Incom, Walrus.<br/>
		/// </remarks>
		IList<ITrimmingRangeKeyframe?> Keyframes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrimmedRecordingRanges: 'TrimmedRecordingRange[]' in Contact, Incom, Walrus.<br/>
		/// Flags: none in Contact, Incom, Walrus.<br/>
		/// </remarks>
		IList<ITrimmedRecordingRange> TrimmedRecordingRanges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
