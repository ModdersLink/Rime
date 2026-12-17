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

/// <summary>VoiceOverIntervalNodeConfigData, in Havana, Warsaw.</summary>
public interface IVoiceOverIntervalNodeConfigData : IVoiceOverNodeConfigData
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IVoiceOverInterval> Interval { get; set; }
}
