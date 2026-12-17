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

/// <summary>SoldierEntityData, in Havana, Venice, Warsaw.</summary>
public interface ISoldierEntityData : ICharacterEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	List<int> AbortSpawnInvisibilityInputs { get; set; }
	CtrRef<ISoldierAimingConstraintsData> AimingConstraints { get; set; }
	CtrRef<ISoldierAutoAimData> AutoAim { get; set; }
	RefArray<IBoneFakePhysicsData> BoneFakePhysics { get; set; }
	RefArray<IBreathControlData> BreathControl { get; set; }
	/// <summary>In Havana.</summary>
	float BulletDamageModifier { get; set; }
	CtrRef<ICharacterPhysicsData> CharacterPhysics { get; set; }
	bool CollisionEnabled { get; set; }
	CtrRef<ICollisionData> CollisionInfo { get; set; }
	bool EnableGroundmapLighting { get; set; }
	float ExplosionDamageModifier { get; set; }
	Vec3 FLIRKeyColor { get; set; }
	float FLIRValue { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FallDamageThreshold { get; set; }
	bool FreeSpaceCheck { get; set; }
	CtrRef<ISoldierHeadCollisionData> HeadCollision { get; set; }
	CtrRef<ISoldierHealthModuleData> HealthModule { get; set; }
	List<IHidableSoldierMeshWeaponPart> HidableMeshParts { get; set; }
	bool HumanPlayerControlled { get; set; }
	float ImpulseReactionTime { get; set; }
	bool InteractiveManDownAllowed { get; set; }
	bool IsPushable { get; set; }
	bool LowerGunOnOwnTeam { get; set; }
	/// <summary>In Venice.</summary>
	List<ISoldierMeshData> Meshes1p { get; set; }
	/// <summary>In Venice.</summary>
	List<ISoldierMeshData> Meshes3p { get; set; }
	bool PhysicsControlled { get; set; }
	bool ProximityCheck { get; set; }
	float RegenerationDelayModifier { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowHumanSquadHudIndicator { get; set; }
	bool ShowNametag { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowOnMiniMap { get; set; }
	bool ShowWeaponWhenDead { get; set; }
	CtrRef<ISoldierSprintSettingsData> SprintSettings { get; set; }
	/// <summary>In Havana.</summary>
	bool Stealth { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IStreamGroupData> StreamGroup1p { get; set; }
	/// <summary>In Havana.</summary>
	float TripwireDelayModifier { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IUIPartData> UIParts { get; set; }
	bool UseSpineXRotation { get; set; }
}
