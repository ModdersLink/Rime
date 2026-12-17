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

/// <summary>ExplosionPackEntityData, in Havana, Venice, Warsaw.</summary>
public interface IExplosionPackEntityData : IMeshProjectileEntityData
{
	/// <summary>In Havana.</summary>
	bool AllowEnemyInteraction { get; set; }
	/// <summary>In Havana.</summary>
	bool AllowFriendlyInteraction { get; set; }
	float DefuseRadius { get; set; }
	/// <summary>In Havana.</summary>
	float DetonationDelay { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> DisarmExplosion { get; set; }
	/// <summary>In Havana.</summary>
	bool Disarmable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IExplosionPackTrigger> ExplosionPackTriggers { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ForceProxyConvergence { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float GravityScale { get; set; }
	/// <summary>In Venice.</summary>
	bool HasRemoteDetonator { get; set; }
	/// <summary>In Venice.</summary>
	bool HasVehicleDetonation { get; set; }
	float Health { get; set; }
	/// <summary>In Venice.</summary>
	UIHudIcon Icon { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string IconName { get; set; }
	/// <summary>In Havana.</summary>
	bool IgnoreFriendlyFireRules { get; set; }
	/// <summary>In Havana.</summary>
	bool IsAffectedByRFJammer { get; set; }
	/// <summary>In Havana.</summary>
	bool IsAttachableToVehicles { get; set; }
	bool IsDestructible { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ProxyConvergenceDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ProxyConvergenceDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ProxyConvergenceInstantOnAttach { get; set; }
	bool ReceivesExplosionDamage { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ShowInSpectatorUI { get; set; }
	ISoldierDetonationData SoldierDetonationData { get; set; }
	float SpottedTime { get; set; }
	float TimeToLiveOnPlayerDeath { get; set; }
	/// <summary>In Havana.</summary>
	float TimeToLiveOnPlayerSwitchTeams { get; set; }
	/// <summary>In Venice.</summary>
	float VehicleDetonationActivationDelay { get; set; }
	/// <summary>In Venice.</summary>
	float VehicleDetonationRadius { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 WorldIconOffset { get; set; }
}
