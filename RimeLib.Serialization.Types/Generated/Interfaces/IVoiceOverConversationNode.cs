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

/// <summary>VoiceOverConversationNode, in Havana, Venice, Warsaw.</summary>
public interface IVoiceOverConversationNode : IVoiceOverStructureNode
{
	RefArray<IVoiceOverStructureNode> BlockedRelationship { get; set; }
	VoiceOverContainerConditionMode ConditionMode { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IVoiceOverConversationInfo Conversation { get; set; }
	RefArray<IVoiceOverStructureNode> FinishedRelationship { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IVoiceOverDialogGroup> Groups { get; set; }
	/// <summary>In Venice.</summary>
	VoiceOverConversationInterruptMode InterruptMode { get; set; }
	CtrRef<IVoiceOverIntervalNode> Interval { get; set; }
	/// <summary>In Venice.</summary>
	sbyte LastSequenceIndex { get; set; }
	/// <summary>In Venice.</summary>
	int Priority { get; set; }
	float Probability { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IVoiceOverPronunciation> Pronunciation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IVoiceOverValueConnection PronunciationIndex { get; set; }
	/// <summary>In Venice.</summary>
	VoiceOverConversationQueueMode QueueMode { get; set; }
	/// <summary>In Venice.</summary>
	float Relevancy { get; set; }
	/// <summary>In Havana.</summary>
	IVoiceOverValueConnection SourceWearingMask { get; set; }
	/// <summary>In Venice.</summary>
	sbyte TrackCount { get; set; }
}
