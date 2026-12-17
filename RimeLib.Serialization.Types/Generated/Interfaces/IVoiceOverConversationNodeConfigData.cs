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

/// <summary>VoiceOverConversationNodeConfigData, in Havana, Warsaw.</summary>
public interface IVoiceOverConversationNodeConfigData : IVoiceOverNodeConfigData
{
	/// <summary>In Havana, Warsaw.</summary>
	VoiceOverContainerConditionMode ConditionMode { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IVoiceOverConversationInfo Conversation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Probability { get; set; }
}
