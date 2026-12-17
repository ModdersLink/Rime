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

/// <summary>VeniceSoldierHealthModuleData, in Havana, Venice, Warsaw.</summary>
public interface IVeniceSoldierHealthModuleData : ISoldierHealthModuleData
{
	ISoldierHealthModuleBinding Binding { get; set; }
	float CriticalFakeImmortalTime { get; set; }
	float ImmortalTimeAfterSpawn { get; set; }
	bool InteractiveManDown { get; set; }
	IPoseConstraintsData InteractiveManDownPoseConstraints { get; set; }
	float InteractiveManDownThreshold { get; set; }
	IRotateToHitData ManDownRotate { get; set; }
	float ManDownStateHealthPoints { get; set; }
	float ManDownStateTime { get; set; }
	/// <summary>In Venice.</summary>
	float PostReviveHealth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PostReviveRegenerationDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PostReviveRegenerationRate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PostReviveRegenerationTime { get; set; }
	float PostReviveResponseTime { get; set; }
	float RegenerationDelay { get; set; }
	float RegenerationRate { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ReviveQueryDelay { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ReviveQueryDuration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ReviveQueryHealth { get; set; }
	float SprintDisabledDamageThreshold { get; set; }
	float SprintDisabledWhenDamagedTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool TakeDamageInInteractiveMandown { get; set; }
	float TimeForCorpse { get; set; }
}
