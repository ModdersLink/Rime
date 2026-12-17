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

/// <summary>SyncedBFSettings, in Havana, Venice, Warsaw.</summary>
public interface ISyncedBFSettings : ISystemSettings
{
	bool AllUnlocksUnlocked { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool CommanderEnabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint CommanderSize { get; set; }
	/// <summary>In Havana.</summary>
	int CuratedUnlockListIndex { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DisableHitIndicators { get; set; }
	/// <summary>In Havana.</summary>
	bool DisableSurvivalistDuringMelee { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool DisableVehicleCommanderActions { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string FieldSpecLevels { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool FieldUpgradeSystemActive { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ForceCrashWhenIgnoringDamage { get; set; }
	float GameModeCounterModifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsCompetitive { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string JesusModeForPlayerTag { get; set; }
	/// <summary>In Venice.</summary>
	bool MemoryDefragGlobal { get; set; }
	/// <summary>In Venice.</summary>
	bool MemoryDefragUI { get; set; }
	/// <summary>In Venice.</summary>
	bool MemoryGarbageCollectHavok { get; set; }
	bool No3dSpotting { get; set; }
	bool NoHud { get; set; }
	/// <summary>In Havana.</summary>
	bool NoKillFeed { get; set; }
	bool NoMinimap { get; set; }
	bool NoMinimapSpotting { get; set; }
	bool NoNameTag { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool NotifyServerWhenIgnoringDamage { get; set; }
	bool OnlySquadLeaderSpawn { get; set; }
	/// <summary>In Havana.</summary>
	bool RequireReadyPlayersToStart { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool RevertBackToBF3KillerCamera { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RoundTimeLimit { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ServerTypeValues ServerType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int Team1Faction { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int Team2Faction { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int Team3Faction { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int Team4Faction { get; set; }
	bool TeamSwitchingAllowed { get; set; }
	/// <summary>In Venice.</summary>
	bool UnlicensedUnlocksUnlocked { get; set; }
}
