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

/// <summary>SortIndexByValueNodeData, in Havana.</summary>
public interface ISortIndexByValueNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> Regions { get; set; }
}
