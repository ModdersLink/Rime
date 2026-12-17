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

/// <summary>EventDelayNodeData, in Havana.</summary>
public interface IEventDelayNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> EventDelayNodeSegment { get; set; }
}
