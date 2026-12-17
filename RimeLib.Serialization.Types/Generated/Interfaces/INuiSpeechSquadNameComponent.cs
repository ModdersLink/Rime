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

/// <summary>NuiSpeechSquadNameComponent, in Warsaw.</summary>
public interface INuiSpeechSquadNameComponent : INuiSpeechPhraseComponent
{
	/// <summary>In Warsaw.</summary>
	CtrRef<INuiSpeechSquadNames> SquadNames { get; set; }
}
