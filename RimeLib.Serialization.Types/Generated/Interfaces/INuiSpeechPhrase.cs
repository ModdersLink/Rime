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

/// <summary>NuiSpeechPhrase, in Havana, Warsaw.</summary>
public interface INuiSpeechPhrase : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<INuiSpeechConfidencePolicySetup> ConfidencePolicy { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Description { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	NuiSpeechPhraseHintMode DescriptionMode { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int NumericId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	NuiSpeechPhraseType PhraseType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string SuccessMessage { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Tag { get; set; }
}
