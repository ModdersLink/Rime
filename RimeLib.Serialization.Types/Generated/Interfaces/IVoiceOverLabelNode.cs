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

/// <summary>VoiceOverLabelNode, in Havana, Venice, Warsaw.</summary>
public interface IVoiceOverLabelNode : IVoiceOverExpressionNode
{
	CtrRef<IVoiceOverValue> False { get; set; }
	VoiceOverLabelSourceMode SourceMode { get; set; }
	RefArray<IVoiceOverLabelSource> Sources { get; set; }
	CtrRef<IVoiceOverValue> True { get; set; }
	VoiceOverLabelCompareMode UnwantedCompareMode { get; set; }
	RefArray<IVoiceOverLabel> UnwantedLabels { get; set; }
	VoiceOverLabelCompareMode WantedCompareMode { get; set; }
	RefArray<IVoiceOverLabel> WantedLabels { get; set; }
}
