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

/// <summary>HavanaActionSpotEntityData, in Havana.</summary>
public interface IHavanaActionSpotEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	bool AutoActivate { get; set; }
	/// <summary>In Havana.</summary>
	float CommitmentRecoverTime { get; set; }
	/// <summary>In Havana.</summary>
	float CommitmentTime { get; set; }
	/// <summary>In Havana.</summary>
	List<IActionSpotCondition> Conditions { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	float InteractionTime { get; set; }
	/// <summary>In Havana.</summary>
	float MaxAIDistance { get; set; }
	/// <summary>In Havana.</summary>
	float MaxPlayerDistance { get; set; }
	/// <summary>In Havana.</summary>
	float MinEnemyDistance { get; set; }
	/// <summary>In Havana.</summary>
	float MinEnemyToAIDistance { get; set; }
	/// <summary>In Havana.</summary>
	float MinFriendlyDistance { get; set; }
	/// <summary>In Havana.</summary>
	float MinPlayerDistance { get; set; }
	/// <summary>In Havana.</summary>
	bool OneUsePerUser { get; set; }
	/// <summary>In Havana.</summary>
	ActionSpotPriority Priority { get; set; }
	/// <summary>In Havana.</summary>
	ActionSpotSubPriority SubPriority { get; set; }
	/// <summary>In Havana.</summary>
	TeamId Team { get; set; }
	/// <summary>In Havana.</summary>
	float UserDistanceHandicap { get; set; }
}
