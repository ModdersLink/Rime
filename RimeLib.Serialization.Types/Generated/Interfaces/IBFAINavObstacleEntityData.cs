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

/// <summary>BFAINavObstacleEntityData, in Havana.</summary>
public interface IBFAINavObstacleEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	bool AutoCreateOnInit { get; set; }
	/// <summary>In Havana.</summary>
	float BoundingRadius { get; set; }
	/// <summary>In Havana.</summary>
	TeamId ExcludeTeamFilter { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	List<int> Layers { get; set; }
	/// <summary>In Havana.</summary>
	BFAINavObstaclePenalty Penalty { get; set; }
	/// <summary>In Havana.</summary>
	float TimeToLive { get; set; }
}
