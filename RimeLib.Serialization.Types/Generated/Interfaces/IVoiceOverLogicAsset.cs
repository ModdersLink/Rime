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

/// <summary>VoiceOverLogicAsset, in Havana, Venice, Warsaw.</summary>
public interface IVoiceOverLogicAsset : IAsset
{
	RefArray<IVoiceOverEvent> Events { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IVoiceOverLogicFlowConfigData> FlowConfigs { get; set; }
	RefArray<IVoiceOverLogicFlow> Flows { get; set; }
	RefArray<IVoiceOverGroup> Groups { get; set; }
	CtrRef<IVoiceOverSystemAsset> System { get; set; }
}
