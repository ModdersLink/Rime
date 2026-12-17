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

/// <summary>NuiSpeechConfidencePolicy, in Havana, Warsaw.</summary>
public interface INuiSpeechConfidencePolicy : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	float MinimumConfidence { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SingleWordConfidence { get; set; }
}
