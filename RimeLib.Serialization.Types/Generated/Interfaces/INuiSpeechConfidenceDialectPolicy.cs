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

/// <summary>NuiSpeechConfidenceDialectPolicy, in Havana, Warsaw.</summary>
public interface INuiSpeechConfidenceDialectPolicy : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	Dialect Dialect { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<INuiSpeechConfidencePolicy> Policy { get; set; }
}
