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

/// <summary>LfoNodeData, in Havana, Venice, Warsaw.</summary>
public interface ILfoNodeData : IAudioGraphNodeData
{
	IAudioGraphNodePort Amplitude { get; set; }
	IAudioGraphNodePort Hz { get; set; }
	float Max { get; set; }
	float Min { get; set; }
	IAudioGraphNodePort Out { get; set; }
	bool StartAtRandomValue { get; set; }
}
