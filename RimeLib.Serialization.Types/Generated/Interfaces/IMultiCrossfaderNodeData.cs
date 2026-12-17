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

/// <summary>MultiCrossfaderNodeData, in Havana, Venice, Warsaw.</summary>
public interface IMultiCrossfaderNodeData : IAudioGraphNodeData
{
	IAudioGraphNodePort Control { get; set; }
	RefArray<IMultiCrossfaderGroup> CrossfaderGroups { get; set; }
	bool LockControlValue { get; set; }
	IAudioGraphNodePort Start { get; set; }
	IAudioGraphNodePort Stop { get; set; }
}
