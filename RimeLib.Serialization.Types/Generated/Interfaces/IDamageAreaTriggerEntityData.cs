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

/// <summary>DamageAreaTriggerEntityData, in Havana, Venice, Warsaw.</summary>
public interface IDamageAreaTriggerEntityData : ITriggerEntityData
{
	bool DamageBangers { get; set; }
	bool DamageCharacters { get; set; }
	float DamagePerSecond { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DamageProjectiles { get; set; }
	float DamageTime { get; set; }
	bool DamageVehicles { get; set; }
	bool ExcludeImmortalCharactersInTeam { get; set; }
	bool ExcludeShieldedSoldiers { get; set; }
	/// <summary>In Havana.</summary>
	bool IsExplosionDamage { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsNeverTriggeredByPlayer { get; set; }
	TeamId TeamOfImmortalCharacters { get; set; }
}
