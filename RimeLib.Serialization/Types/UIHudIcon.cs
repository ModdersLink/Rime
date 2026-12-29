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
	/// UIHudIcon, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// General enum: its values are not any game's values, each game's enum maps to it by member name.
	/// </summary>
	public enum UIHudIcon
	{
		/// <remarks>MOHW: 0.</remarks>
		UIHudIcon_Unused,

		/// <remarks>MOHW: 1.</remarks>
		UIHudIcon_LocalPlayer,

		/// <remarks>MOHW: 2.</remarks>
		UIHudIcon_LocalDirection,

		/// <remarks>MOHW: 3.</remarks>
		UIHudIcon_FriendlyPlayer,

		/// <remarks>MOHW: 4.</remarks>
		UIHudIcon_EnemyPlayer,

		/// <remarks>MOHW: 5.</remarks>
		UIHudIcon_NeutralPlayer,

		/// <remarks>MOHW: 6.</remarks>
		UIHudIcon_SquadMember,

		/// <remarks>MOHW: 7.</remarks>
		UIHudIcon_SquadLeader,

		/// <remarks>MOHW: 8.</remarks>
		UIHudIcon_SquadLeaderTargeted,

		/// <remarks>MOHW: 9.</remarks>
		UIHudIcon_Vehicle,

		/// <remarks>MOHW: 10.</remarks>
		UIHudIcon_PrimaryObjective,

		/// <remarks>MOHW: 11.</remarks>
		UIHudIcon_PrimaryObjectiveBlink,

		/// <remarks>MOHW: 12.</remarks>
		UIHudIcon_SecondaryObjective,

		/// <remarks>MOHW: 13.</remarks>
		UIHudIcon_AreaMapMarker,

		/// <remarks>MOHW: 14.</remarks>
		UIHudIcon_ObjectiveDestroy,

		/// <remarks>MOHW: 15.</remarks>
		UIHudIcon_ObjectiveScout,

		/// <remarks>MOHW: 16.</remarks>
		UIHudIcon_ObjectiveDefend,

		/// <remarks>MOHW: 17.</remarks>
		UIHudIcon_ObjectiveMoveTo,

		/// <remarks>MOHW: 18.</remarks>
		UIHudIcon_ObjectiveAttack,

		/// <remarks>MOHW: 19.</remarks>
		UIHudIcon_ObjectiveFollow,

		/// <remarks>MOHW: 20.</remarks>
		UIHudIcon_ObjectiveGeneral,

		/// <remarks>MOHW: 21.</remarks>
		UIHudICon_UAV,

		/// <remarks>MOHW: 22.</remarks>
		UIHudIcon_AmmoCrate,

		/// <remarks>MOHW: 23.</remarks>
		UIHudIcon_MedicBag,

		/// <remarks>MOHW: 24.</remarks>
		UIHudIcon_C4,

		/// <remarks>MOHW: 25.</remarks>
		UIHudIcon_ATMine,

		/// <remarks>MOHW: 26.</remarks>
		UIHudIcon_StationaryWeapon,

		/// <remarks>MOHW: 27.</remarks>
		UIHudIcon_North,

		/// <remarks>MOHW: 28.</remarks>
		UIHudIcon_South,

		/// <remarks>MOHW: 29.</remarks>
		UIHudIcon_West,

		/// <remarks>MOHW: 30.</remarks>
		UIHudIcon_East,

		/// <remarks>MOHW: 31.</remarks>
		UIHudIcon_NeutralFlag,

		/// <remarks>MOHW: 32.</remarks>
		UIHudIcon_FriendlyFlag,

		/// <remarks>MOHW: 33.</remarks>
		UIHudIcon_EnemyFlag,

		/// <remarks>MOHW: 34.</remarks>
		UIHudIcon_FriendlyBase,

		/// <remarks>MOHW: 35.</remarks>
		UIHudIcon_EnemyBase,

		/// <remarks>MOHW: 36.</remarks>
		UIHudIcon_Team1Flag,

		/// <remarks>MOHW: 37.</remarks>
		UIHudIcon_Team2Flag,

		/// <remarks>MOHW: 38.</remarks>
		UIHudIcon_NeutralFlagLit,

		/// <remarks>MOHW: 39.</remarks>
		UIHudIcon_FriendlyFlagLit,

		/// <remarks>MOHW: 40.</remarks>
		UIHudIcon_EnemyFlagLit,

		/// <remarks>MOHW: 41.</remarks>
		UIHudIcon_SelectableSpawnPoint,

		/// <remarks>MOHW: 42.</remarks>
		UIHudIcon_SelectedSpawnPoint,

		/// <remarks>MOHW: 43.</remarks>
		UIHudIcon_NonSelectableSpawnPoint,

		/// <remarks>MOHW: 44.</remarks>
		UIHudIcon_FriendlyFlagUnderAttack,

		/// <remarks>MOHW: 45.</remarks>
		UIHudIcon_EnemyFlagUnderAttack,

		/// <remarks>MOHW: 46.</remarks>
		UIHudIcon_OrderAttack,

		/// <remarks>MOHW: 47.</remarks>
		UIHudIcon_OrderDefend,

		/// <remarks>MOHW: 48.</remarks>
		UIHudIcon_OrderAttackObserved,

		/// <remarks>MOHW: 49.</remarks>
		UIHudIcon_OrderDefendObserved,

		/// <remarks>MOHW: 50.</remarks>
		UIHudIcon_Boat,

		/// <remarks>MOHW: 51.</remarks>
		UIHudIcon_Car,

		/// <remarks>MOHW: 52.</remarks>
		UIHudIcon_Jeep,

		/// <remarks>MOHW: 53.</remarks>
		UIHudIcon_HeliAttack,

		/// <remarks>MOHW: 54.</remarks>
		UIHudIcon_HeliScout,

		/// <remarks>MOHW: 55.</remarks>
		UIHudIcon_Tank,

		/// <remarks>MOHW: 56.</remarks>
		UIHudIcon_TankIFV,

		/// <remarks>MOHW: 57.</remarks>
		UIHudIcon_TankArty,

		/// <remarks>MOHW: 58.</remarks>
		UIHudIcon_TankAA,

		/// <remarks>MOHW: 59.</remarks>
		UIHudIcon_TankAT,

		/// <remarks>MOHW: 60.</remarks>
		UIHudIcon_Jet,

		/// <remarks>MOHW: 61.</remarks>
		UIHudIcon_JetBomber,

		/// <remarks>MOHW: 62.</remarks>
		UIHudIcon_Stationary,

		/// <remarks>MOHW: 63.</remarks>
		UIHudIcon_Strategic,

		/// <remarks>MOHW: 64.</remarks>
		UIHudIcon_MotionRadarSweep,

		/// <remarks>MOHW: 65.</remarks>
		UIHudIcon_NeedBackup,

		/// <remarks>MOHW: 66.</remarks>
		UIHudIcon_NeedAmmo,

		/// <remarks>MOHW: 67.</remarks>
		UIHudIcon_NeedMedic,

		/// <remarks>MOHW: 68.</remarks>
		UIHudIcon_NeedPickup,

		/// <remarks>MOHW: 69.</remarks>
		UIHudIcon_NeedRepair,

		/// <remarks>MOHW: 70.</remarks>
		UIHudIcon_KitAssault,

		/// <remarks>MOHW: 71.</remarks>
		UIHudIcon_KitDemolition,

		/// <remarks>MOHW: 72.</remarks>
		UIHudIcon_KitRecon,

		/// <remarks>MOHW: 73.</remarks>
		UIHudIcon_KitSpecialist,

		/// <remarks>MOHW: 74.</remarks>
		UIHudIcon_KitSupport,

		/// <remarks>MOHW: 75.</remarks>
		UIHudIcon_KitMedic,

		/// <remarks>MOHW: 76.</remarks>
		UIHudIcon_KitEngineer,

		/// <remarks>MOHW: 77.</remarks>
		UIHudIcon_KitPickupAssault,

		/// <remarks>MOHW: 78.</remarks>
		UIHudIcon_KitPickupDemolition,

		/// <remarks>MOHW: 79.</remarks>
		UIHudIcon_KitPickupRecon,

		/// <remarks>MOHW: 80.</remarks>
		UIHudIcon_KitPickupSpecialist,

		/// <remarks>MOHW: 81.</remarks>
		UIHudIcon_KitPickupSupport,

		/// <remarks>MOHW: 82.</remarks>
		UIHudIcon_KitPickupMedic,

		/// <remarks>MOHW: 83.</remarks>
		UIHudIcon_KitPickupEngineer,

		/// <remarks>MOHW: 84.</remarks>
		UIHudIcon_Pickup,

		/// <remarks>MOHW: 85.</remarks>
		UIHudIcon_TaggedVehicle,

		/// <remarks>MOHW: 86.</remarks>
		UIHudIcon_LaserPaintedVehicle,

		/// <remarks>MOHW: 87.</remarks>
		UIHudIcon_HeliTargetEnemy,

		/// <remarks>MOHW: 88.</remarks>
		UIHudIcon_HeliTargetFriendly,

		/// <remarks>MOHW: 89.</remarks>
		UIHudIcon_ArtilleryTarget,

		/// <remarks>MOHW: 90.</remarks>
		UIHudIcon_NeutralFlagAttacker,

		/// <remarks>MOHW: 91.</remarks>
		UIHudIcon_FriendlyFlagAttacker,

		/// <remarks>MOHW: 92.</remarks>
		UIHudIcon_EnemyFlagAttacker,

		/// <remarks>MOHW: 93.</remarks>
		UIHudIcon_LaserTarget,

		/// <remarks>MOHW: 94.</remarks>
		UIHudIcon_ObjectiveAttacker,

		/// <remarks>MOHW: 95.</remarks>
		UIHudIcon_ObjectiveDefender,

		/// <remarks>MOHW: 96.</remarks>
		UIHudIcon_HealthbarBackground,

		/// <remarks>MOHW: 97.</remarks>
		UIHudIcon_Healthbar,

		/// <remarks>MOHW: 98.</remarks>
		UIHudIcon_RadarSweepComponent,

		/// <remarks>MOHW: 99.</remarks>
		UIHudIcon_Blank,

		/// <remarks>MOHW: 100.</remarks>
		UIHudIcon_LocalPlayerBigIcon,

		/// <remarks>MOHW: 101.</remarks>
		UIHudIcon_LocalPlayerOutOfMap,

		/// <remarks>MOHW: 102.</remarks>
		UIHudIcon_PrimaryObjectiveLarge,

		/// <remarks>MOHW: 103.</remarks>
		UIHudIcon_TargetUnlocked,

		/// <remarks>MOHW: 104.</remarks>
		UIHudIcon_TargetLocked,

		/// <remarks>MOHW: 105.</remarks>
		UIHudIcon_TargetLocking,

		/// <remarks>MOHW: 106.</remarks>
		UIHudIcon_ArtilleryStrikeNametag,

		/// <remarks>MOHW: 107.</remarks>
		UIHudIcon_ArtilleryStrikeMinimap,

		/// <remarks>MOHW: 108.</remarks>
		UIHudIcon_CapturePointContested,

		/// <remarks>MOHW: 109.</remarks>
		UIHudIcon_CapturePointDefended,

		/// <remarks>MOHW: 110.</remarks>
		UIHudIcon_RoundBar,

		/// <remarks>MOHW: 111.</remarks>
		UIHudIcon_RoundBarBg,

		/// <remarks>MOHW: 112.</remarks>
		UIHudIcon_RoundBarBgPlate,

		/// <remarks>MOHW: 113.</remarks>
		UIHudIcon_SnapOvalArrow,

		/// <remarks>MOHW: 114.</remarks>
		UIHudIcon_SquadleaderBg,

		/// <remarks>MOHW: 115.</remarks>
		UIHudIcon_VehicleBg,

		/// <remarks>MOHW: 116.</remarks>
		UIHudIcon_NonTakeableControlPoint,

		/// <remarks>MOHW: 117.</remarks>
		UIHudIcon_SpottedPosition,

		/// <remarks>MOHW: 118.</remarks>
		UIHudIcon_Grenade,

		/// <remarks>MOHW: 119.</remarks>
		UIHudIcon_Revive,

		/// <remarks>MOHW: 120.</remarks>
		UIHudIcon_Repair,

		/// <remarks>MOHW: 121.</remarks>
		UIHudIcon_Interact,

		/// <remarks>MOHW: 122.</remarks>
		UIHudIcon_Voip,

		/// <remarks>MOHW: 123.</remarks>
		UIHudIcon_Claymore,

		/// <remarks>MOHW: 124.</remarks>
		UIHudIcon_EodBot,

		/// <remarks>MOHW: 125.</remarks>
		UIHudIcon_Explosive,

		/// <remarks>MOHW: 126.</remarks>
		UIHudIcon_LaserDesignator,

		/// <remarks>MOHW: 127.</remarks>
		UIHudIcon_Mav,

		/// <remarks>MOHW: 128.</remarks>
		UIHudIcon_Mortar,

		/// <remarks>MOHW: 129.</remarks>
		UIHudIcon_RadioBeacon,

		/// <remarks>MOHW: 130.</remarks>
		UIHudIcon_Ugs,

		/// <remarks>MOHW: 131.</remarks>
		UIHudIcon_PercetageBarMiddle,

		/// <remarks>MOHW: 132.</remarks>
		UIHudIcon_PercetageBarEdge,

		/// <remarks>MOHW: 133.</remarks>
		UIHudIcon_PercentageBarBackground,

		/// <remarks>MOHW: 134.</remarks>
		UIHudIcon_TankLC,

		/// <remarks>MOHW: 135.</remarks>
		UIHudIcon_HeliTrans,

		/// <remarks>MOHW: 136.</remarks>
		UIHudIcon_StaticAT,

		/// <remarks>MOHW: 137.</remarks>
		UIHudIcon_StaticAA,

		/// <remarks>MOHW: 138.</remarks>
		UIHudIcon_SprintBoost,

		/// <remarks>MOHW: 139.</remarks>
		UIHudIcon_AmmoBoost,

		/// <remarks>MOHW: 140.</remarks>
		UIHudIcon_ExplosiveBoost,

		/// <remarks>MOHW: 141.</remarks>
		UIHudIcon_ExplosiveResistBoost,

		/// <remarks>MOHW: 142.</remarks>
		UIHudIcon_SuppressionBoost,

		/// <remarks>MOHW: 143.</remarks>
		UIHudIcon_SuppressionResistBoost,

		/// <remarks>MOHW: 144.</remarks>
		UIHudIcon_GrenadeBoost,

		/// <remarks>MOHW: 145.</remarks>
		UIHudIcon_HealSpeedBoost,

		/// <remarks>MOHW: 146.</remarks>
		UIHudIcon_NeedAmmoHighlight,

		/// <remarks>MOHW: 147.</remarks>
		UIHudIcon_NeedMedicHighlight,

		/// <remarks>MOHW: 148.</remarks>
		UIHudIcon_NeedRepairHighlight,

		/// <remarks>MOHW: 149.</remarks>
		UIHudIcon_NeedPickupHighlight,

		/// <remarks>MOHW: 150.</remarks>
		UIHudIcon_PlayerDead,

		/// <remarks>MOHW: 151.</remarks>
		UIHudIcon_AmmoCrateNotReady,

		/// <remarks>MOHW: 152.</remarks>
		UIHudIcon_AmmoCrateReady,

		/// <remarks>MOHW: 153.</remarks>
		UIHudIcon_friendlyClaymore,

		/// <remarks>MOHW: 154.</remarks>
		UIHudIcon_friendlyRemoteCharge,

		/// <remarks>MOHW: 155.</remarks>
		UIHudIcon_MapMarker_A_Blue,

		/// <remarks>MOHW: 156.</remarks>
		UIHudIcon_MapMarker_A_BlueFlash,

		/// <remarks>MOHW: 157.</remarks>
		UIHudIcon_MapMarker_A_Gray,

		/// <remarks>MOHW: 158.</remarks>
		UIHudIcon_MapMarker_A_GrayFlash,

		/// <remarks>MOHW: 159.</remarks>
		UIHudIcon_mapMarker_A_Orange,

		/// <remarks>MOHW: 160.</remarks>
		UIHudIcon_mapMarker_A_OrangeFlash,

		/// <remarks>MOHW: 161.</remarks>
		UIHudIcon_MapMarker_B_Blue,

		/// <remarks>MOHW: 162.</remarks>
		UIHudIcon_MapMarker_B_BlueFlash,

		/// <remarks>MOHW: 163.</remarks>
		UIHudIcon_MapMarker_B_Gray,

		/// <remarks>MOHW: 164.</remarks>
		UIHudIcon_MapMarker_B_GrayFlash,

		/// <remarks>MOHW: 165.</remarks>
		UIHudIcon_mapMarker_B_Orange,

		/// <remarks>MOHW: 166.</remarks>
		UIHudIcon_mapMarker_B_OrangeFlash,

		/// <remarks>MOHW: 167.</remarks>
		UIHudIcon_MapMarker_C_Blue,

		/// <remarks>MOHW: 168.</remarks>
		UIHudIcon_MapMarker_C_BlueFlash,

		/// <remarks>MOHW: 169.</remarks>
		UIHudIcon_MapMarker_C_Gray,

		/// <remarks>MOHW: 170.</remarks>
		UIHudIcon_MapMarker_C_GrayFlash,

		/// <remarks>MOHW: 171.</remarks>
		UIHudIcon_mapMarker_C_Orange,

		/// <remarks>MOHW: 172.</remarks>
		UIHudIcon_mapMarker_C_OrangeFlash,

		/// <remarks>MOHW: 173.</remarks>
		UIHudIcon_Count
	}
}
