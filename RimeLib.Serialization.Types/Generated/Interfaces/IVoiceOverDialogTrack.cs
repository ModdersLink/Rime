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

/// <summary>VoiceOverDialogTrack, in Havana, Venice, Warsaw.</summary>
public interface IVoiceOverDialogTrack : IDataContainer
{
	RefArray<IVoiceOverDialogClip> Clips { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte GroupIndex { get; set; }
	CtrRef<IAudioGraphNodeData> Output { get; set; }
	CtrRef<IVoiceOverConversationQueueGroup> QueueGroup { get; set; }
	CtrRef<IAudioGraphNodeData> SamplerNode { get; set; }
	List<IVoiceOverDialogTakeMapping> TakeIndexMapping { get; set; }
	VoiceOverDialogTakeBehavior TakeSwitching { get; set; }
	bool TakeSwitchingOnResume { get; set; }
}
