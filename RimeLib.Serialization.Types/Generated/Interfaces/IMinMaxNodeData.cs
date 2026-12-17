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

/// <summary>MinMaxNodeData, in Havana, Venice, Warsaw.</summary>
public interface IMinMaxNodeData : IAudioGraphNodeData
{
	IAudioGraphNodePort Max { get; set; }
	IAudioGraphNodePort Min { get; set; }
	IAudioGraphNodePort X { get; set; }
	IAudioGraphNodePort Y { get; set; }
}
