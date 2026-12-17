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

/// <summary>NuiSpeechEntityPhrase, in Havana, Warsaw.</summary>
public interface INuiSpeechEntityPhrase : INuiSpeechPhrase
{
	/// <summary>In Havana, Warsaw.</summary>
	ScreenActionInputEventType EventType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int Parameter { get; set; }
}
