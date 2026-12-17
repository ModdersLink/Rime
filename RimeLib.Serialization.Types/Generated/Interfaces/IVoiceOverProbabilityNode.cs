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

/// <summary>VoiceOverProbabilityNode, in Havana, Venice, Warsaw.</summary>
public interface IVoiceOverProbabilityNode : IVoiceOverExpressionNode
{
	CtrRef<IVoiceOverValue> False { get; set; }
	float Probability { get; set; }
	CtrRef<IVoiceOverValue> True { get; set; }
}
