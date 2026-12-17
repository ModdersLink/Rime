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

/// <summary>NumberGeneratorNodeData, in Havana, Venice, Warsaw.</summary>
public interface INumberGeneratorNodeData : IAudioGraphNodeData
{
	float Max { get; set; }
	float Min { get; set; }
	NumberGeneratorMode Mode { get; set; }
	IAudioGraphNodePort Trigger { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	NumberGeneratorNodeVersion Version { get; set; }
	IAudioGraphNodePort Y { get; set; }
}
