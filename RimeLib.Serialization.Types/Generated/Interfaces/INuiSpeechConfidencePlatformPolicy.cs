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

/// <summary>NuiSpeechConfidencePlatformPolicy, in Havana, Warsaw.</summary>
public interface INuiSpeechConfidencePlatformPolicy : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<INuiSpeechConfidencePolicy> DefaultPolicy { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<INuiSpeechConfidenceDialectPolicy> DialectPolicies { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	GamePlatform Platform { get; set; }
}
