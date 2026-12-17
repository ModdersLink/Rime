///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>NuiSpeechGrammarAsset, in Havana, Warsaw.</summary>
public interface INuiSpeechGrammarAsset : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<INuiSpeechConfidencePolicySetup> ConfidencePolicy { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<INuiSpeechGrammarBundleAsset> GrammarBundle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<INuiSpeechPhrase> Phrases { get; set; }
}
