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

/// <summary>SimpleTransformNodeData, in Havana, Venice, Warsaw.</summary>
public interface ISimpleTransformNodeData : IAudioGraphNodeData
{
	AngleUnit AngleUnit { get; set; }
	SimpleTransformOperation Operation { get; set; }
	IAudioGraphNodePort X { get; set; }
	IAudioGraphNodePort Y { get; set; }
	IAudioGraphNodePort Z { get; set; }
}
