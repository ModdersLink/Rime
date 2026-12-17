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

/// <summary>SequenceGeneratorNodeData, in Havana, Venice, Warsaw.</summary>
public interface ISequenceGeneratorNodeData : IAudioGraphNodeData
{
	IAudioGraphNodePort Max { get; set; }
	IAudioGraphNodePort Min { get; set; }
	IAudioGraphNodePort Reset { get; set; }
	IAudioGraphNodePort Step { get; set; }
	IAudioGraphNodePort Trigger { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UpdateValueOnEvents { get; set; }
	IAudioGraphNodePort Value { get; set; }
}
