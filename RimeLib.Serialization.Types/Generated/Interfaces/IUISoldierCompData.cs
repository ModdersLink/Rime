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

/// <summary>UISoldierCompData, in Havana, Venice, Warsaw.</summary>
public interface IUISoldierCompData : IUIComponentData
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ArmoredInsertUnlock { get; set; }
	float CriticalHealthThreshold { get; set; }
	float EKGLineAlpha { get; set; }
	float EKGLineThickness { get; set; }
	int FocusAbilityIndex { get; set; }
	float HitShaderDamageMultiplier { get; set; }
	float HitShaderGradientDurationMultiplier { get; set; }
	float HitShaderIndicatorDurationMultiplier { get; set; }
	float HitShaderMaxDamage { get; set; }
	float HitShaderMinDamage { get; set; }
	int RangerPTProgramAbilityIndex { get; set; }
	int ShockTraumaAbilityIndex { get; set; }
	bool SpawnOnSquadLeaders { get; set; }
	bool UseSquadSpawn { get; set; }
	bool UseVehicleTeamSpawn { get; set; }
}
