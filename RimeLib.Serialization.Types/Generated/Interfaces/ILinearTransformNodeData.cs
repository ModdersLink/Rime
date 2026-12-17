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

/// <summary>LinearTransformNodeData, in Havana, Venice, Warsaw.</summary>
public interface ILinearTransformNodeData : IAudioGraphNodeData
{
	IAudioGraphNodePort K { get; set; }
	IAudioGraphNodePort M { get; set; }
	IAudioGraphNodePort X { get; set; }
	IAudioGraphNodePort Y { get; set; }
}
