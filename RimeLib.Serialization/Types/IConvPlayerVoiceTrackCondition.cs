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
	/// ConvPlayerVoiceTrackCondition, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IConvPlayerVoiceTrackCondition :
		ITimelineTrackDataConditionsBase
	{
		/// <remarks>
		/// VoiceIds: 'VoiceIdEntry[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IVoiceIdEntry> VoiceIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
