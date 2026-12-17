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

/// <summary>WeaponComponentData, in Havana, Venice, Warsaw.</summary>
public interface IWeaponComponentData : IComponentData
{
	CtrRef<IGameAIWeaponData> AIData { get; set; }
	/// <summary>In Venice.</summary>
	bool AnimatePhysics { get; set; }
	WeaponClassification Classification { get; set; }
	CtrRef<IWeaponData> CustomWeaponType { get; set; }
	string DamageGiverName { get; set; }
	float DamageMultiplier { get; set; }
	float ExplosionDamageMultiplier { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IHealthStateData> HealthStates { get; set; }
	float ImpulseStrength { get; set; }
	/// <summary>In Venice.</summary>
	bool IsFragile { get; set; }
	/// <summary>In Venice.</summary>
	bool IsNetworkable { get; set; }
	/// <summary>In Venice.</summary>
	bool IsSupported { get; set; }
	/// <summary>In Venice.</summary>
	bool IsWindow { get; set; }
	float LockTimeMultiplier { get; set; }
	float LockingAcceptanceAngleMultiplier { get; set; }
	float OverheatDropPerSecondMultiplier { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IPartLinkData> PartLinks { get; set; }
	Vec3 ProjectileSpawnOffset { get; set; }
	/// <summary>In Havana.</summary>
	float RateOfFireMultiplier { get; set; }
	float ReloadTimeMultiplier { get; set; }
	bool SequentialFiring { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 TargetPositionOverride { get; set; }
	CtrRef<IWeaponFiringData> WeaponFiring { get; set; }
	uint WeaponItemHash { get; set; }
	CtrRef<IMeshAsset> WeaponMesh { get; set; }
}
