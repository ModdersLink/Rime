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
	/// NuiSpeechComplexPhrase, declared in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface INuiSpeechComplexPhrase :
		INuiSpeechPhrase
	{
		/// <remarks>
		/// PhraseComponents: 'NuiSpeechPhraseComponent[]' in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<INuiSpeechPhraseComponent?> PhraseComponents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
