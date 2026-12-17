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

/// <summary>ScaleClampNodeData, in Havana, Venice, Warsaw.</summary>
public interface IScaleClampNodeData : IAudioGraphNodeData
{
	IAudioGraphNodePort In { get; set; }
	IAudioGraphNodePort InMax { get; set; }
	IAudioGraphNodePort InMin { get; set; }
	IAudioGraphNodePort Out { get; set; }
	IAudioGraphNodePort OutMax { get; set; }
	IAudioGraphNodePort OutMin { get; set; }
}
