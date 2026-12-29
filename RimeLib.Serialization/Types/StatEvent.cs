///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// StatEvent, declared in Contact, DAI, Havana, Incom, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// General enum: its values are not any game's values, each game's enum maps to it by member name.
	/// </summary>
	public enum StatEvent
	{
		/// <remarks>MOHW: 0.</remarks>
		StatEvent_Kill,

		/// <remarks>MOHW: 1.</remarks>
		StatEvent_Kill_In_X,

		/// <remarks>MOHW: 2.</remarks>
		StatEvent_Kill_As_X,

		/// <remarks>MOHW: 3.</remarks>
		StatEvent_Killed_By_X,

		/// <remarks>MOHW: 4.</remarks>
		StatEvent_Kill_With_X,

		/// <remarks>MOHW: 5.</remarks>
		StatEvent_KillWith_X_As_Y,

		/// <remarks>MOHW: 6.</remarks>
		StatEvent_SupportedKill_As_X,

		/// <remarks>MOHW: 7.</remarks>
		StatEvent_KillDistance,

		/// <remarks>MOHW: 8.</remarks>
		StatEvent_KillOf_X_As_Y,

		/// <remarks>MOHW: 9.</remarks>
		StatEvent_KillOf_X_In_Y,

		/// <remarks>MOHW: 10.</remarks>
		StatEvent_TeamKill,

		/// <remarks>MOHW: 11.</remarks>
		StatEvent_AvengerKill,

		/// <remarks>MOHW: 12.</remarks>
		StatEvent_SquadAvengerKill,

		/// <remarks>MOHW: 13.</remarks>
		StatEvent_SaviorKill,

		/// <remarks>MOHW: 14.</remarks>
		StatEvent_BuddySaviorKill,

		/// <remarks>MOHW: 15.</remarks>
		StatEvent_BuddySaved,

		/// <remarks>MOHW: 16.</remarks>
		StatEvent_DriverAssist,

		/// <remarks>MOHW: 17.</remarks>
		StatEvent_TeamDriverAssist,

		/// <remarks>MOHW: 18.</remarks>
		StatEvent_SquadDriverAssist,

		/// <remarks>MOHW: 19.</remarks>
		StatEvent_PassengerAssist,

		/// <remarks>MOHW: 20.</remarks>
		StatEvent_TeamPassengerAssist,

		/// <remarks>MOHW: 21.</remarks>
		StatEvent_SquadPassengerAssist,

		/// <remarks>MOHW: 22.</remarks>
		StatEvent_RoadKill,

		/// <remarks>MOHW: 23.</remarks>
		StatEvent_UAV_KillAssist,

		/// <remarks>MOHW: 24.</remarks>
		StatEvent_Jammer_KillAssist,

		/// <remarks>MOHW: 25.</remarks>
		StatEvent_Death,

		/// <remarks>MOHW: 26.</remarks>
		StatEvent_Death_As_X,

		/// <remarks>MOHW: 27.</remarks>
		StatEvent_DeathWith_X,

		/// <remarks>MOHW: 28.</remarks>
		StatEvent_Death_In_GameMode_X,

		/// <remarks>MOHW: 29.</remarks>
		StatEvent_Death_InPlatoon,

		/// <remarks>MOHW: 30.</remarks>
		StatEvent_DoubleKill,

		/// <remarks>MOHW: 31.</remarks>
		StatEvent_TripleKill,

		/// <remarks>MOHW: 32.</remarks>
		StatEvent_MultiKill,

		/// <remarks>MOHW: 33.</remarks>
		StatEvent_PeakOrLeanKill,

		/// <remarks>MOHW: 34.</remarks>
		StatEvent_SecondaryZoomKill,

		/// <remarks>MOHW: 35.</remarks>
		StatEvent_PostMortemKill,

		/// <remarks>MOHW: 36.</remarks>
		StatEvent_BulletMultiKill,

		/// <remarks>MOHW: 37.</remarks>
		StatEvent_KillStreak,

		/// <remarks>MOHW: 38.</remarks>
		StatEvent_KillStreakX,

		/// <remarks>MOHW: 39.</remarks>
		StatEvent_CancelKillStreak,

		/// <remarks>MOHW: 40.</remarks>
		StatEvent_Comeback,

		/// <remarks>MOHW: 41.</remarks>
		StatEvent_SquadWipe,

		/// <remarks>MOHW: 42.</remarks>
		StatEvent_NemesisKill,

		/// <remarks>MOHW: 43.</remarks>
		StatEvent_NemesisKillX,

		/// <remarks>MOHW: 44.</remarks>
		StatEvent_CancelNemesisKill,

		/// <remarks>MOHW: 45.</remarks>
		StatEvent_SecondsAs_X,

		/// <remarks>MOHW: 46.</remarks>
		StatEvent_SecondsWith_X,

		/// <remarks>MOHW: 47.</remarks>
		StatEvent_SecondsIn_X,

		/// <remarks>MOHW: 48.</remarks>
		StatEvent_SecondsOn_X,

		/// <remarks>MOHW: 49.</remarks>
		StatEvent_SecondsIn_GameMode_X,

		/// <remarks>MOHW: 50.</remarks>
		StatEvent_SecondsIn_WithBuddy,

		/// <remarks>MOHW: 51.</remarks>
		StatEvent_SecondsIn_WithoutBuddy,

		/// <remarks>MOHW: 52.</remarks>
		StatEvent_Destroy_X,

		/// <remarks>MOHW: 53.</remarks>
		StatEvent_Destroy_X_As_Y,

		/// <remarks>MOHW: 54.</remarks>
		StatEvent_Destroy_X_In_Y,

		/// <remarks>MOHW: 55.</remarks>
		StatEvent_DestroyWith_X_As_Y,

		/// <remarks>MOHW: 56.</remarks>
		StatEvent_Destroy_X_With_Y,

		/// <remarks>MOHW: 57.</remarks>
		StatEvent_DestroyExplosives,

		/// <remarks>MOHW: 58.</remarks>
		StatEvent_Disabled_X,

		/// <remarks>MOHW: 59.</remarks>
		StatEvent_KillOfWith_X_As_Y,

		/// <remarks>MOHW: 60.</remarks>
		StatEvent_TaggedDamageAssist_X,

		/// <remarks>MOHW: 61.</remarks>
		StatEvent_Tagged_X,

		/// <remarks>MOHW: 62.</remarks>
		StatEvent_SuppressWith_X_As_Y,

		/// <remarks>MOHW: 63.</remarks>
		StatEvent_Level_X_Completed_Y_Difficulty,

		/// <remarks>MOHW: 64.</remarks>
		StatEvent_Level_X_Completed_Y_Difficulty_WithTimeValue,

		/// <remarks>MOHW: 65.</remarks>
		StatEvent_CleanLevel_X_Completed,

		/// <remarks>MOHW: 66.</remarks>
		StatEvent_RoundOverOutcome_X_On_Y,

		/// <remarks>MOHW: 67.</remarks>
		StatEvent_RoundOver_Won_with_Friend_As_Buddy,

		/// <remarks>MOHW: 68.</remarks>
		StatEvent_Rounds,

		/// <remarks>MOHW: 69.</remarks>
		StatEvent_Headshot_X_With_Y,

		/// <remarks>MOHW: 70.</remarks>
		StatEvent_HeadshotAs_X_With_Y,

		/// <remarks>MOHW: 71.</remarks>
		StatEvent_HeadshotDistance_With_X,

		/// <remarks>MOHW: 72.</remarks>
		StatEvent_HeadshotDistance_As_X,

		/// <remarks>MOHW: 73.</remarks>
		StatEvent_HeadshotDistance_In_GameMode_X,

		/// <remarks>MOHW: 74.</remarks>
		StatEvent_HeadshotDistance_InPlatoon,

		/// <remarks>MOHW: 75.</remarks>
		StatEvent_Headshot_As_X,

		/// <remarks>MOHW: 76.</remarks>
		StatEvent_Headshoted_As_X,

		/// <remarks>MOHW: 77.</remarks>
		StatEvent_Headshot_With_X,

		/// <remarks>MOHW: 78.</remarks>
		StatEvent_Headshot_In_GameMode_X,

		/// <remarks>MOHW: 79.</remarks>
		StatEvent_Headshot_InPlatoon,

		/// <remarks>MOHW: 80.</remarks>
		StatEvent_SelfHeal,

		/// <remarks>MOHW: 81.</remarks>
		StatEvent_BestSquad,

		/// <remarks>MOHW: 82.</remarks>
		StatEvent_ShotsFired_With_X,

		/// <remarks>MOHW: 83.</remarks>
		StatEvent_ShotsHit_With_X,

		/// <remarks>MOHW: 84.</remarks>
		StatEvent_ShotsFired_As_X,

		/// <remarks>MOHW: 85.</remarks>
		StatEvent_ShotsHit_As_X,

		/// <remarks>MOHW: 86.</remarks>
		StatEvent_ShotsFired_In_GameMode_X,

		/// <remarks>MOHW: 87.</remarks>
		StatEvent_ShotsHit_In_GameMode_X,

		/// <remarks>MOHW: 88.</remarks>
		StatEvent_ShotsFired_In_Platoon,

		/// <remarks>MOHW: 89.</remarks>
		StatEvent_ShotsHit_In_Platoon,

		/// <remarks>MOHW: 90.</remarks>
		StatEvent_ActiveSpot,

		/// <remarks>MOHW: 91.</remarks>
		StatEvent_SpotAssist,

		/// <remarks>MOHW: 92.</remarks>
		StatEvent_SpotAssistFrom_X,

		/// <remarks>MOHW: 93.</remarks>
		StatEvent_SuppressionAssist,

		/// <remarks>MOHW: 94.</remarks>
		StatEvent_Heal,

		/// <remarks>MOHW: 95.</remarks>
		StatEvent_TeamHeal,

		/// <remarks>MOHW: 96.</remarks>
		StatEvent_SquadHeal,

		/// <remarks>MOHW: 97.</remarks>
		StatEvent_Revive,

		/// <remarks>MOHW: 98.</remarks>
		StatEvent_TeamRevive,

		/// <remarks>MOHW: 99.</remarks>
		StatEvent_SquadRevive,

		/// <remarks>MOHW: 100.</remarks>
		StatEvent_ReviveAccepted,

		/// <remarks>MOHW: 101.</remarks>
		StatEvent_TeamReviveAccepted,

		/// <remarks>MOHW: 102.</remarks>
		StatEvent_SquadReviveAccepted,

		/// <remarks>MOHW: 103.</remarks>
		StatEvent_ManDownRevive,

		/// <remarks>MOHW: 104.</remarks>
		StatEvent_Resupply,

		/// <remarks>MOHW: 105.</remarks>
		StatEvent_TeamResupply,

		/// <remarks>MOHW: 106.</remarks>
		StatEvent_SquadResupply,

		/// <remarks>MOHW: 107.</remarks>
		StatEvent_RecvSquadResupply,

		/// <remarks>MOHW: 108.</remarks>
		StatEvent_KillAssist,

		/// <remarks>MOHW: 109.</remarks>
		StatEvent_Repair,

		/// <remarks>MOHW: 110.</remarks>
		StatEvent_TeamRepair,

		/// <remarks>MOHW: 111.</remarks>
		StatEvent_SquadRepair,

		/// <remarks>MOHW: 112.</remarks>
		StatEvent_VehicleDestroyAssist,

		/// <remarks>MOHW: 113.</remarks>
		StatEvent_TreeDestroyed,

		/// <remarks>MOHW: 114.</remarks>
		StatEvent_WallDestroyed,

		/// <remarks>MOHW: 115.</remarks>
		StatEvent_CaptureCapturePoint,

		/// <remarks>MOHW: 116.</remarks>
		StatEvent_CaptureCapturePointAssist,

		/// <remarks>MOHW: 117.</remarks>
		StatEvent_CaptureCapturePoint_Smoke_Assist,

		/// <remarks>MOHW: 118.</remarks>
		StatEvent_NeutralizeCapturePoint,

		/// <remarks>MOHW: 119.</remarks>
		StatEvent_NeutralizeCapturePointAssist,

		/// <remarks>MOHW: 120.</remarks>
		StatEvent_CapturePointDefense,

		/// <remarks>MOHW: 121.</remarks>
		StatEvent_CapturePointAttack,

		/// <remarks>MOHW: 122.</remarks>
		StatEvent_CrateArmed,

		/// <remarks>MOHW: 123.</remarks>
		StatEvent_CrateDisarmed,

		/// <remarks>MOHW: 124.</remarks>
		StatEvent_CrateDestroyed,

		/// <remarks>MOHW: 125.</remarks>
		StatEvent_CrateDefendKill,

		/// <remarks>MOHW: 126.</remarks>
		StatEvent_CrateAttackKill,

		/// <remarks>MOHW: 127.</remarks>
		StatEvent_SquadDefendOrder,

		/// <remarks>MOHW: 128.</remarks>
		StatEvent_SquadAttackOrder,

		/// <remarks>MOHW: 129.</remarks>
		StatEvent_SquadLeaderDefendOrder,

		/// <remarks>MOHW: 130.</remarks>
		StatEvent_SquadLeaderAttackOrder,

		/// <remarks>MOHW: 131.</remarks>
		StatEvent_RankUp,

		/// <remarks>MOHW: 132.</remarks>
		StatEvent_UniqueAward,

		/// <remarks>MOHW: 133.</remarks>
		StatEvent_DogTag,

		/// <remarks>MOHW: 134.</remarks>
		StatEvent_DogTagSavior,

		/// <remarks>MOHW: 135.</remarks>
		StatEvent_UnlocksGrantRankUp_X,

		/// <remarks>MOHW: 136.</remarks>
		StatEvent_UnlocksGrantRankUp_X_Y,

		/// <remarks>MOHW: 137.</remarks>
		StatEvent_UnlocksGrantRankUp_As_X,

		/// <remarks>MOHW: 138.</remarks>
		StatEvent_Redeploys_As_X,

		/// <remarks>MOHW: 139.</remarks>
		StatEvent_Deploy_As_Unit_X,

		/// <remarks>MOHW: 140.</remarks>
		StatEvent_DeploymentUnit_With_Kit_X,

		/// <remarks>MOHW: 141.</remarks>
		StatEvent_ScorePoints_As_X,

		/// <remarks>MOHW: 142.</remarks>
		StatEvent_ScorePoints_With_X,

		/// <remarks>MOHW: 143.</remarks>
		StatEvent_ScorePoints_In_GameMode_X,

		/// <remarks>MOHW: 144.</remarks>
		StatEvent_ScorePoints_In_Level_X,

		/// <remarks>MOHW: 145.</remarks>
		StatEvent_ScorePoints_SupportAction_X,

		/// <remarks>MOHW: 146.</remarks>
		StatEvent_ScorePoints_InPlatoon,

		/// <remarks>MOHW: 147.</remarks>
		StatEvent_ReceiveBuddyPoints,

		/// <remarks>MOHW: 148.</remarks>
		StatEvent_GiveBuddyPoints,

		/// <remarks>MOHW: 149.</remarks>
		StatEvent_ScoreChain_As_X,

		/// <remarks>MOHW: 150.</remarks>
		StatEvent_ScoreChain_With_X,

		/// <remarks>MOHW: 151.</remarks>
		StatEvent_ScoreChain_In_GameMode_X,

		/// <remarks>MOHW: 152.</remarks>
		StatEvent_ScoreChain_WithBuddy,

		/// <remarks>MOHW: 153.</remarks>
		StatEvent_ScoreChain_InPlatoon,

		/// <remarks>MOHW: 154.</remarks>
		StatEvent_SupportActions_As_X,

		/// <remarks>MOHW: 155.</remarks>
		StatEvent_SupportActions_With_X,

		/// <remarks>MOHW: 156.</remarks>
		StatEvent_SupportActions_In_GameMode_X,

		/// <remarks>MOHW: 157.</remarks>
		StatEvent_SupportActions_WithBuddy,

		/// <remarks>MOHW: 158.</remarks>
		StatEvent_SupportActions_InPlatoon,

		/// <remarks>MOHW: 159.</remarks>
		StatEvent_Kills_With_SupportAction_X,

		/// <remarks>MOHW: 160.</remarks>
		StatEvent_Kills_In_GameMode_X,

		/// <remarks>MOHW: 161.</remarks>
		StatEvent_Kills_InPlatoon,

		/// <remarks>MOHW: 162.</remarks>
		StatEvent_KillStreak_As_X,

		/// <remarks>MOHW: 163.</remarks>
		StatEvent_KillStreak_With_X,

		/// <remarks>MOHW: 164.</remarks>
		StatEvent_KillStreak_In_GameMode_X,

		/// <remarks>MOHW: 165.</remarks>
		StatEvent_KillStreak_InPlatoon,

		/// <remarks>MOHW: 166.</remarks>
		StatEvent_SquadSpawn,

		/// <remarks>MOHW: 167.</remarks>
		StatEvent_SquadSpawnOnRemoteVehicle_X,

		/// <remarks>MOHW: 168.</remarks>
		StatEvent_Suicide,

		/// <remarks>MOHW: 169.</remarks>
		StatEvent_GainAward_X,

		/// <remarks>MOHW: 170.</remarks>
		StatEvent_PlayerScoreboardPosition_X,

		/// <remarks>MOHW: 171.</remarks>
		StatEvent_GainedHighestRank,

		/// <remarks>MOHW: 172.</remarks>
		StatEvent_GainedHighestUnlockInBucket_X,

		/// <remarks>MOHW: 173.</remarks>
		StatEvent_CombatMission_BombPlanted,

		/// <remarks>MOHW: 174.</remarks>
		StatEvent_CombatMission_BombPlanted_Smoke_Assist,

		/// <remarks>MOHW: 175.</remarks>
		StatEvent_CombatMission_BombDefused,

		/// <remarks>MOHW: 176.</remarks>
		StatEvent_CombatMission_BombDefused_Smoke_Assist,

		/// <remarks>MOHW: 177.</remarks>
		StatEvent_CombatMission_BombExploded,

		/// <remarks>MOHW: 178.</remarks>
		StatEvent_CombatMission_ObjectiveComplete,

		/// <remarks>MOHW: 179.</remarks>
		StatEvent_BombSquad_BombPlanted,

		/// <remarks>MOHW: 180.</remarks>
		StatEvent_BombSquad_BombDefused,

		/// <remarks>MOHW: 181.</remarks>
		StatEvent_BombSquad_BombExploded,

		/// <remarks>MOHW: 182.</remarks>
		StatEvent_BombSquad_ObjectiveComplete,

		/// <remarks>MOHW: 183.</remarks>
		StatEvent_SectorControl_FlagCaptured,

		/// <remarks>MOHW: 184.</remarks>
		StatEvent_SectorControl_FlagCaptured_Smoke_Assist,

		/// <remarks>MOHW: 185.</remarks>
		StatEvent_ObjectiveRaid_BombPlanted,

		/// <remarks>MOHW: 186.</remarks>
		StatEvent_ObjectiveRaid_BombDefused,

		/// <remarks>MOHW: 187.</remarks>
		StatEvent_ObjectiveRaid_ObjectiveComplete,

		/// <remarks>MOHW: 188.</remarks>
		StatEvent_SportMode_PickedUpFlag,

		/// <remarks>MOHW: 189.</remarks>
		StatEvent_SportMode_TeammatePickedUpFlag,

		/// <remarks>MOHW: 190.</remarks>
		StatEvent_SportMode_CapturedFlag,

		/// <remarks>MOHW: 191.</remarks>
		StatEvent_SportMode_CapturedFlag_Smoke_Assist,

		/// <remarks>MOHW: 192.</remarks>
		StatEvent_SportMode_TeammateCapturedFlag,

		/// <remarks>MOHW: 193.</remarks>
		StatEvent_SportMode_TeammateCapturedFlag_Smoke_Assist,

		/// <remarks>MOHW: 194.</remarks>
		StatEvent_SportMode_RoundWin,

		/// <remarks>MOHW: 195.</remarks>
		StatEvent_SportMode_ShutOut,

		/// <remarks>MOHW: 196.</remarks>
		StatEvent_SportMode_FlagDefense,

		/// <remarks>MOHW: 197.</remarks>
		StatEvent_SportMode_Killed_The_Flag_Carrier,

		/// <remarks>MOHW: 198.</remarks>
		StatEvent_SportMode_Got_A_Kill_While_Flag_Carrier,

		/// <remarks>MOHW: 199.</remarks>
		StatEvent_SportMode_Survived,

		/// <remarks>MOHW: 200.</remarks>
		StatEvent_CaptureTheFlag_PickedUpFlagFromBase,

		/// <remarks>MOHW: 201.</remarks>
		StatEvent_CaptureTheFlag_PickedUpDroppedFlag,

		/// <remarks>MOHW: 202.</remarks>
		StatEvent_CaptureTheFlag_CapturedFlag,

		/// <remarks>MOHW: 203.</remarks>
		StatEvent_CaptureTheFlag_CapturedFlag_Smoke_Assist,

		/// <remarks>MOHW: 204.</remarks>
		StatEvent_CaptureTheFlag_RescuedFlag,

		/// <remarks>MOHW: 205.</remarks>
		StatEvent_CaptureTheFlag_KilledFlagCarrier,

		/// <remarks>MOHW: 206.</remarks>
		StatEvent_CaptureTheFlag_DefendedFlag,

		/// <remarks>MOHW: 207.</remarks>
		StatEvent_CaptureTheFlag_GotKillHoldingFlag,

		/// <remarks>MOHW: 208.</remarks>
		StatEvent_DefensiveSupportAction_1,

		/// <remarks>MOHW: 209.</remarks>
		StatEvent_DefensiveSupportAction_2,

		/// <remarks>MOHW: 210.</remarks>
		StatEvent_DefensiveSupportAction_3,

		/// <remarks>MOHW: 211.</remarks>
		StatEvent_DefensiveSupportAction_4,

		/// <remarks>MOHW: 212.</remarks>
		StatEvent_DefensiveSupportAction_5,

		/// <remarks>MOHW: 213.</remarks>
		StatEvent_DefensiveSupportAction_6,

		/// <remarks>MOHW: 214.</remarks>
		StatEvent_ForceEnemyVehicleRetreat,

		/// <remarks>MOHW: 215.</remarks>
		StatEvent_Misc_X_and_Y,

		/// <remarks>MOHW: 216.</remarks>
		StatEvent_TotalScoreOn_X_Difficulty_Y,

		/// <remarks>MOHW: 217.</remarks>
		StatEvent_Damage_GameMode_X_Team_Y,

		/// <remarks>MOHW: 218.</remarks>
		StatEvent_Invalid,

		/// <remarks>MOHW: 219.</remarks>
		StatEvent_Damage,

		/// <remarks>MOHW: 220.</remarks>
		StatEvent_WasAvenged,

		/// <remarks>MOHW: 221.</remarks>
		StatEvent_WasSquadAvenged,

		/// <remarks>MOHW: 222.</remarks>
		StatEvent_KilledBuddySpawnCandidate,

		/// <remarks>MOHW: 223.</remarks>
		StatEvent_DestroyRadarJammer,

		/// <remarks>MOHW: 224.</remarks>
		StatEvent_DisabledEnemyUAV,

		/// <remarks>MOHW: 225.</remarks>
		StatEvent_BestFireTeam,

		/// <remarks>MOHW: 226.</remarks>
		StatEvent_KilledDangerCloseMedalOwner,

		/// <remarks>MOHW: 227.</remarks>
		StatEvent_Rankup_Class,

		/// <remarks>MOHW: 228.</remarks>
		StatEvent_National_Pride_Token_Spent,

		/// <remarks>MOHW: 229.</remarks>
		StatEvent_RoundOver_Played_Platoon_Unit,

		/// <remarks>MOHW: 230.</remarks>
		StatEvent_RelativeSecondsAs_Platoon_Home_Unit,

		/// <remarks>MOHW: 231.</remarks>
		StatEvent_GetAmmoFromBuddy,

		/// <remarks>MOHW: 232.</remarks>
		StatEvent_SurvivedCriticalHealth,

		/// <remarks>MOHW: 233.</remarks>
		StatEvent_UnlockedAllBreachMethods,

		/// <remarks>MOHW: 234.</remarks>
		StatEvent_UsedAllBreachMethods,

		/// <remarks>MOHW: 235.</remarks>
		StatEvent_Kill_With_Disposable,

		/// <remarks>MOHW: 236.</remarks>
		StatEvent_LAST_ITEM
	}
}
