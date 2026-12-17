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

/// <summary>VoiceOverLabelNodeConfigData, in Havana, Warsaw.</summary>
public interface IVoiceOverLabelNodeConfigData : IVoiceOverNodeConfigData
{
	/// <summary>In Havana, Warsaw.</summary>
	VoiceOverLabelSourceMode SourceMode { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	VoiceOverLabelCompareMode UnwantedCompareMode { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IVoiceOverLabel> UnwantedLabels { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	VoiceOverLabelCompareMode WantedCompareMode { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IVoiceOverLabel> WantedLabels { get; set; }
}
