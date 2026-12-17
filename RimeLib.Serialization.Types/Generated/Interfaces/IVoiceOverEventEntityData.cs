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

/// <summary>VoiceOverEventEntityData, in Havana, Venice, Warsaw.</summary>
public interface IVoiceOverEventEntityData : IEntityData
{
	CtrRef<IVoiceOverNamedValue> EventPlayer { get; set; }
	CtrRef<IVoiceOverNamedValue> ExtraEventPlayer { get; set; }
	float FinishedDelay { get; set; }
	bool RunOnce { get; set; }
	float TriggerDelay { get; set; }
	CtrRef<IVoiceOverEvent> VoEvent { get; set; }
}
