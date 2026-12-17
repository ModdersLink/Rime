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

/// <summary>BFAINavObstacleSpawnerComponentData, in Havana.</summary>
public interface IBFAINavObstacleSpawnerComponentData : IGameComponentData
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> NavObstacle { get; set; }
	/// <summary>In Havana.</summary>
	bool NavObstacleManagesItsOwnLifeTime { get; set; }
}
