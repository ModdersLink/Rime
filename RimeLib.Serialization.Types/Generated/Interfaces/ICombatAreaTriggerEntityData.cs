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

/// <summary>CombatAreaTriggerEntityData, in Havana, Venice, Warsaw.</summary>
public interface ICombatAreaTriggerEntityData : ISpatialEntityData
{
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	CtrRef<IBulletEntityData> DeserterProjectile { get; set; }
	bool Enabled { get; set; }
	float InitalSpeed { get; set; }
	bool IsAiAllowedOutside { get; set; }
	bool IsTeamSpecific { get; set; }
	float MaxRandomSpawnHeight { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	float SpawnHeight { get; set; }
	float StrikeRadius { get; set; }
	TeamId Team { get; set; }
	uint TimeToReturn { get; set; }
	/// <summary>In Havana.</summary>
	bool UseTransitionGeometry { get; set; }
}
