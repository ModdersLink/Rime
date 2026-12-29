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
	/// AudioEnvelopeSwitcherNodeConfigData, declared in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IAudioEnvelopeSwitcherNodeConfigData :
		IAudioGraphNodeConfigData
	{
		/// <remarks>
		/// AudioEnvelopes: 'AudioEnvelopeAsset[]' in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<IAudioEnvelopeAsset?> AudioEnvelopes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
