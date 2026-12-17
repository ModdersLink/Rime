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

/// <summary>BulletEntityData, in Havana, Venice, Warsaw.</summary>
public interface IBulletEntityData : IMeshProjectileEntityData
{
	float DamageFalloffEndDistance { get; set; }
	float DamageFalloffStartDistance { get; set; }
	float DetonationTimeVariation { get; set; }
	float DistributeDamageOverTime { get; set; }
	CtrRef<IExplosionEntityData> DudExplosion { get; set; }
	float EndDamage { get; set; }
	float FirstFrameTravelDistance { get; set; }
	CtrRef<ISoundAsset> FlyBySound { get; set; }
	float FlyBySoundRadius { get; set; }
	float FlyBySoundSpeed { get; set; }
	float Gravity { get; set; }
	bool HasVehicleDetonation { get; set; }
	float ImpactImpulse { get; set; }
	/// <summary>In Havana.</summary>
	float ImpactImpulseMultiplier { get; set; }
	bool InstantHit { get; set; }
	float Stamina { get; set; }
	float StartDamage { get; set; }
	bool StopTrailEffectOnUnspawn { get; set; }
	float TimeToArmExplosion { get; set; }
	float VehicleDetonationActivationDelay { get; set; }
	float VehicleDetonationRadius { get; set; }
}
