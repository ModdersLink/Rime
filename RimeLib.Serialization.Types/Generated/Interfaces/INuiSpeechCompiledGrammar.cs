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

/// <summary>NuiSpeechCompiledGrammar, in Warsaw.</summary>
public interface INuiSpeechCompiledGrammar : IAsset
{
	/// <summary>In Warsaw.</summary>
	List<byte> Data { get; set; }
	/// <summary>In Warsaw.</summary>
	Dialect Dialect { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<INuiSpeechGrammarBundleAsset> GrammarBundle { get; set; }
	/// <summary>In Warsaw.</summary>
	RefArray<INuiSpeechPhraseVariation> PhraseVariations { get; set; }
	/// <summary>In Warsaw.</summary>
	uint Size { get; set; }
}
