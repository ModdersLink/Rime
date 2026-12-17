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

/// <summary>NuiSpeechGrammarBundleAsset, in Warsaw.</summary>
public interface INuiSpeechGrammarBundleAsset : IAsset
{
	/// <summary>In Warsaw.</summary>
	CtrRef<INuiSpeechConfidencePolicySetup> ConfidencePolicy { get; set; }
	/// <summary>In Warsaw.</summary>
	RefArray<INuiSpeechGrammarAsset> Grammars { get; set; }
}
