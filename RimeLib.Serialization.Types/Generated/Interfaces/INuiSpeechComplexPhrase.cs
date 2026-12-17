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

/// <summary>NuiSpeechComplexPhrase, in Warsaw.</summary>
public interface INuiSpeechComplexPhrase : INuiSpeechPhrase
{
	/// <summary>In Warsaw.</summary>
	RefArray<INuiSpeechPhraseComponent> PhraseComponents { get; set; }
}
