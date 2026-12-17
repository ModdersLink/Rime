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

/// <summary>VoiceOverVariableNodeConfigData, in Havana, Warsaw.</summary>
public interface IVoiceOverVariableNodeConfigData : IVoiceOverNodeConfigData
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IVoiceOverNamedValue> Source { get; set; }
}
