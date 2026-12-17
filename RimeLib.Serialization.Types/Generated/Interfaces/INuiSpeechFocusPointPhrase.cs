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

/// <summary>NuiSpeechFocusPointPhrase, in Warsaw.</summary>
public interface INuiSpeechFocusPointPhrase : INuiSpeechPhrase
{
	/// <summary>In Warsaw.</summary>
	NuiSpeechFocusPointAction Action { get; set; }
	/// <summary>In Warsaw.</summary>
	string FocusPointName { get; set; }
}
