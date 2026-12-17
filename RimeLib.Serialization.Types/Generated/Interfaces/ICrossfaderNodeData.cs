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

/// <summary>CrossfaderNodeData, in Havana, Venice, Warsaw.</summary>
public interface ICrossfaderNodeData : IAudioGraphNodeData
{
	IAudioGraphNodePort Ctrl { get; set; }
	IAudioGraphNodePort In1 { get; set; }
	IAudioGraphNodePort In2 { get; set; }
	IAudioGraphNodePort Out { get; set; }
	ISoundGraphPluginRef Plugin1 { get; set; }
	ISoundGraphPluginRef Plugin2 { get; set; }
}
