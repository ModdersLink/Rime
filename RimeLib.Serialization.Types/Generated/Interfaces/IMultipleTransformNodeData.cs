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

/// <summary>MultipleTransformNodeData, in Havana, Warsaw.</summary>
public interface IMultipleTransformNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Result { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IMultipleTransformEntry> Transforms { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort X { get; set; }
}
