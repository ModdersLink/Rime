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
	/// NuiSpeechGrammarAsset, declared in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface INuiSpeechGrammarAsset :
		IAsset
	{
		/// <remarks>
		/// Phrases: 'NuiSpeechPhrase[]' in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		IList<INuiSpeechPhrase?> Phrases
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConfidencePolicy: 'NuiSpeechConfidencePolicySetup' in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		INuiSpeechConfidencePolicySetup? ConfidencePolicy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GrammarBundle: 'NuiSpeechGrammarBundleAsset' in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Genesis, Havana, Jupiter, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		INuiSpeechGrammarBundleAsset? GrammarBundle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
