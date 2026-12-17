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

/// <summary>BFSoldierHealthComponentData, in Havana, Warsaw.</summary>
public interface IBFSoldierHealthComponentData : ISoldierHealthComponentData
{
	/// <summary>In Havana.</summary>
	bool ClassicReviveBulletDamage { get; set; }
	/// <summary>In Havana.</summary>
	bool ClassicReviveExplosiveDamage { get; set; }
	/// <summary>In Havana.</summary>
	float ClassicReviveProhibitedTime { get; set; }
	/// <summary>In Havana.</summary>
	bool ClassicReviveRoadKillDamage { get; set; }
	/// <summary>In Havana.</summary>
	int CorpsePriority { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> EpiPenMesh { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> EpipenHypo { get; set; }
	/// <summary>In Havana.</summary>
	float InterrogationDuration { get; set; }
	/// <summary>In Havana.</summary>
	float InterrogationDurationSP { get; set; }
	/// <summary>In Havana.</summary>
	float NonLethalTakedownDuration { get; set; }
	/// <summary>In Havana.</summary>
	bool SurvivalistBulletDamage { get; set; }
	/// <summary>In Havana.</summary>
	float SurvivalistDeathAnimTime { get; set; }
	/// <summary>In Havana.</summary>
	float SurvivalistEpiPenAnimTime { get; set; }
	/// <summary>In Havana.</summary>
	bool SurvivalistExplosiveDamage { get; set; }
	/// <summary>In Havana.</summary>
	IPoseConstraintsData SurvivalistManDownPoseConstraints { get; set; }
	/// <summary>In Havana.</summary>
	float SurvivalistReviveProhibitedTime { get; set; }
	/// <summary>In Havana.</summary>
	bool SurvivalistRoadKillDamage { get; set; }
	/// <summary>In Havana.</summary>
	float SurvivalistSelfRevivalImmortalTime { get; set; }
	/// <summary>In Havana.</summary>
	float SurvivalistSelfRevivalTime { get; set; }
}
