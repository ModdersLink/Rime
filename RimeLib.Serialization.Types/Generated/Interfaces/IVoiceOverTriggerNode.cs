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

/// <summary>VoiceOverTriggerNode, in Havana, Venice, Warsaw.</summary>
public interface IVoiceOverTriggerNode : IVoiceOverStructureNode
{
	float Delay { get; set; }
	CtrRef<IVoiceOverEvent> Event { get; set; }
	RefArray<IVoiceOverTriggerParameter> Parameters { get; set; }
}
