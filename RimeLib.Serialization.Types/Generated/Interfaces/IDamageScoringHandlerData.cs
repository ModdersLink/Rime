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

/// <summary>DamageScoringHandlerData, in Havana, Venice, Warsaw.</summary>
public interface IDamageScoringHandlerData : IScoringHandlerData
{
	/// <summary>In Havana, Warsaw.</summary>
	float DamageDoneMaxValue { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DamageDoneTimeout { get; set; }
	float DamageTeamVehicleLimit { get; set; }
	float HotVehicleTimeout { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float KillAssistAsKillLimit { get; set; }
	float KillAssistLimit { get; set; }
	float KillAssistTimeout { get; set; }
	float RepairVehicleLimit { get; set; }
	float SaviorDamageLimit { get; set; }
	float SaviorKillTimeout { get; set; }
	float TeamDamageLimit { get; set; }
	float TeamHealingLimit { get; set; }
	float VehicleDestroyAssistLimit { get; set; }
}
