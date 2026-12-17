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

/// <summary>NuiSpeechSettings, in Havana, Warsaw.</summary>
public interface INuiSpeechSettings : ISystemSettings
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<INuiSpeechConfidencePolicySetup> DefaultConfidencePolicy { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<INuiSpeechDialect> DialectsConfiguration { get; set; }
}
