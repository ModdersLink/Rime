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

/// <summary>VoiceOverContainerNode, in Havana, Venice, Warsaw.</summary>
public interface IVoiceOverContainerNode : IVoiceOverStructureNode
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AlwaysResetInterval { get; set; }
	VoiceOverContainerConditionMode ConditionMode { get; set; }
	RefArray<IVoiceOverStructureNode> FalseRelationship { get; set; }
	CtrRef<IVoiceOverIntervalNode> Interval { get; set; }
	float Probability { get; set; }
	RefArray<IVoiceOverStructureNode> TrueRelationship { get; set; }
}
