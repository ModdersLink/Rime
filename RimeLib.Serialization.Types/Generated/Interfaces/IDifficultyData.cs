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

/// <summary>DifficultyData, in Havana, Venice, Warsaw.</summary>
public interface IDifficultyData : IDataContainer
{
	CtrRef<IGameAIDifficultyData> AIData { get; set; }
	int AdrenalineKillLimit { get; set; }
	float AiBulletDamageHumanCooldown { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec2 AttractDistanceFallOffModifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AttractSoftZoneModifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AttractUserInputMultiplierModifier { get; set; }
	float CriticalFakeImmortalModifier { get; set; }
	/// <summary>In Venice.</summary>
	float CriticalHealthJesusModeTimeModifier { get; set; }
	Difficulty Difficulty { get; set; }
	float EnemiesHealthModifier { get; set; }
	float FriendlyDamageModifier { get; set; }
	float FriendsHealthModifier { get; set; }
	PersistenceGameType GameType { get; set; }
	float HumanHealthModifier { get; set; }
	float HumanInCriticalHealth { get; set; }
	float HumanInCriticalHealthDamageModifier { get; set; }
	float HumanRegenerationRateModifier { get; set; }
	float InteractiveManDownDamageModifier { get; set; }
	float InteractiveManDownReviveTime { get; set; }
	float InteractiveManDownTimeMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ReadableName { get; set; }
	Vec3 SnapBoxModifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SnapZoomPostTimeModifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SnapZoomPostTimeNoInputModifier { get; set; }
	Vec3 StickyBoxModifier { get; set; }
	float SuckZoomModifier { get; set; }
	bool UsePitchZoomSnap { get; set; }
	float VehicleDamageModifier { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 VehicleSnapBoxModifier { get; set; }
	/// <summary>In Havana.</summary>
	float VehicleSnapZoomPostTimeModifier { get; set; }
	/// <summary>In Havana.</summary>
	float VehicleSnapZoomPostTimeNoInputModifier { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 VehicleStickyBoxModifier { get; set; }
}
