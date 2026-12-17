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

/// <summary>DeMuxNodeData, in Havana, Venice, Warsaw.</summary>
public interface IDeMuxNodeData : IAudioGraphNodeData
{
	RefArray<IDeMuxOutput> Outputs { get; set; }
	IAudioGraphNodePort Trigger { get; set; }
	IAudioGraphNodePort Value { get; set; }
	bool WrapValue { get; set; }
}
