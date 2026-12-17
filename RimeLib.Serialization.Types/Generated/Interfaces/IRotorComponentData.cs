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

/// <summary>RotorComponentData, in Havana, Venice, Warsaw.</summary>
public interface IRotorComponentData : IComponentData
{
	CtrRef<IEffectBlueprint> BlowEffect { get; set; }
	float ChangeModelRpm { get; set; }
	bool CriticalDamage { get; set; }
	float CriticallyDamagedRotationForce { get; set; }
	/// <summary>In Havana.</summary>
	bool ForceHideRotor { get; set; }
	/// <summary>In Havana.</summary>
	bool ForceLowHideHighShow { get; set; }
	/// <summary>In Havana.</summary>
	bool ForceLowShowHighHide { get; set; }
	bool GroundEffectOnTerrainOnly { get; set; }
	IRotorModelData HighRpmModel { get; set; }
	IRotorModelData LowRpmModel { get; set; }
	bool OnlyTriggerBlowEffectInWater { get; set; }
	RotationAxis RotationAxis { get; set; }
	float RotationMultiplier { get; set; }
	float TriggerGroundEffectHeight { get; set; }
}
