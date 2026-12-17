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

/// <summary>NuiSpeechCommorosePhrase, in Havana, Warsaw.</summary>
public interface INuiSpeechCommorosePhrase : INuiSpeechPhrase
{
	/// <summary>In Havana, Warsaw.</summary>
	NuiSpeechCommoroseApplicabilityCondition ApplicabilityCondition { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string CommoRoseButton { get; set; }
}
