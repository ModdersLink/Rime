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

/// <summary>TriggeredConditionNodeData, in Havana.</summary>
public interface ITriggeredConditionNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> Conditions { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Evaluate { get; set; }
}
