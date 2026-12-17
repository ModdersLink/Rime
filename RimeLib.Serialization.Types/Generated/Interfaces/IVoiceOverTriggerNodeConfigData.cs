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

/// <summary>VoiceOverTriggerNodeConfigData, in Warsaw.</summary>
public interface IVoiceOverTriggerNodeConfigData : IVoiceOverNodeConfigData
{
	/// <summary>In Warsaw.</summary>
	float Delay { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IVoiceOverEvent> Event { get; set; }
	/// <summary>In Warsaw.</summary>
	RefArray<IVoiceOverTriggerParameter> Parameters { get; set; }
}
