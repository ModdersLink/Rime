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

/// <summary>NuiSpeechPhraseVariation, in Warsaw.</summary>
public interface INuiSpeechPhraseVariation : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	CtrRef<INuiSpeechPhrase> Phrase { get; set; }
	/// <summary>In Warsaw.</summary>
	List<string> Pronunciations { get; set; }
	/// <summary>In Warsaw.</summary>
	string Translation { get; set; }
	/// <summary>In Warsaw.</summary>
	int VariationIndex { get; set; }
}
