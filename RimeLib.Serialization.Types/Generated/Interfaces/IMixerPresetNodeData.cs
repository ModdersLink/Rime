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

/// <summary>MixerPresetNodeData, in Havana, Venice, Warsaw.</summary>
public interface IMixerPresetNodeData : IEbxSerializable
{
	CtrRef<IAudioGraphNodeData> Node { get; set; }
	float Value { get; set; }
}
