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

/// <summary>VoiceOverConversationEntityData, in Havana, Warsaw.</summary>
public interface IVoiceOverConversationEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	float BufferTimeout { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IVoiceOverConversationInfo Conversation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FinishedDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool NeedsTriggerResult { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int PronunciationIndex { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool RunOnce { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IVoiceOverConversationEntityTrackInfo> TrackInfos { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TriggerDelay { get; set; }
}
