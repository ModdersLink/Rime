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

/// <summary>ProjectileEntityData, in Havana, Venice, Warsaw.</summary>
public interface IProjectileEntityData : IGamePhysicsEntityData
{
	/// <summary>In Havana.</summary>
	bool AllowInsideExclusionRadius { get; set; }
	/// <summary>In Havana.</summary>
	bool AllowNearNeutralNPC { get; set; }
	string AmmunitionType { get; set; }
	bool DetonateOnTimeout { get; set; }
	CtrRef<IExplosionEntityData> Explosion { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool HideOnDetonation { get; set; }
	AntHitReactionWeaponType HitReactionWeaponType { get; set; }
	float InitMeshHideTime { get; set; }
	float InitialSpeed { get; set; }
	uint MaxCount { get; set; }
	/// <summary>In Havana.</summary>
	float NeutralNPCTestRadius { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ProxyVisualConvergenceDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ProxyVisualConvergenceDuration { get; set; }
	bool ServerProjectileDisabled { get; set; }
	/// <summary>In Venice.</summary>
	bool SuppressOwnerVehicleDamage { get; set; }
	CtrRef<IWeaponSuppressionData> SuppressionData { get; set; }
	float TimeToLive { get; set; }
	/// <summary>In Warsaw.</summary>
	bool VehicleLightingEnable { get; set; }
	float VisualConvergeDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VisualConvergenceDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VisualConvergenceDuration { get; set; }
}
