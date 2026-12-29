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
	/// BFSpartaVoipSpeakerStatusChanged, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IBFSpartaVoipSpeakerStatusChanged :
		ISpartaPayload
	{
		/// <remarks>
		/// SpeakerChanges: 'BFSpartaVoipSpeakerInfo[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IBFSpartaVoipSpeakerInfo> SpeakerChanges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
