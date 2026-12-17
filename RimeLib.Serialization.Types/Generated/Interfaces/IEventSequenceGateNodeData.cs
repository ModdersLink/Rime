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

/// <summary>EventSequenceGateNodeData, in Havana.</summary>
public interface IEventSequenceGateNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana.</summary>
	EventSequenceOrderMode EventSequenceOrderMode { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort OnComplete { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort OnFail { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> Output { get; set; }
	/// <summary>In Havana.</summary>
	IAudioGraphNodePort Reset { get; set; }
}
