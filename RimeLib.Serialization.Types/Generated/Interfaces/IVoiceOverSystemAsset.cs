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

/// <summary>VoiceOverSystemAsset, in Havana, Venice, Warsaw.</summary>
public interface IVoiceOverSystemAsset : IAsset
{
	RefArray<IVoiceOverGlobalConstantValue> Constants { get; set; }
	CtrRef<IVoiceOverConversationQueueGroup> DefaultPositionedQueueGroup { get; set; }
	CtrRef<IVoiceOverPronunciation> DefaultPronunciation { get; set; }
	CtrRef<IVoiceOverConversationQueueGroup> DefaultUnpositionedQueueGroup { get; set; }
	RefArray<IVoiceOverInterval> Intervals { get; set; }
	RefArray<IVoiceOverLabel> Labels { get; set; }
	CtrRef<IAudioLanguage> MasterLanguage { get; set; }
	RefArray<IVoiceOverObject> Objects { get; set; }
	RefArray<IVoiceOverPronunciation> Pronunciations { get; set; }
	RefArray<IVoiceOverConversationQueueGroup> QueueGroups { get; set; }
	RefArray<IVoiceOverObject> Types { get; set; }
}
