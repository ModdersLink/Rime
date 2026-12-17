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

/// <summary>VoiceOverConversationInfo, in Havana, Warsaw.</summary>
public interface IVoiceOverConversationInfo : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IVoiceOverDialogGroup> Groups { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	VoiceOverConversationInterruptMode InterruptMode { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte LastSequenceIndex { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int Priority { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IVoiceOverPronunciation> Pronunciations { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	VoiceOverConversationQueueMode QueueMode { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Relevancy { get; set; }
	/// <summary>In Havana.</summary>
	List<uint> TimeLines { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IVoiceOverDialogTrack> Tracks { get; set; }
}
