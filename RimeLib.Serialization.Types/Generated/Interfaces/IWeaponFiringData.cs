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

/// <summary>WeaponFiringData, in Havana, Venice, Warsaw.</summary>
public interface IWeaponFiringData : IGameDataContainer
{
	bool AbortReloadOnSprint { get; set; }
	int AltDeployId { get; set; }
	float AltDeployTime { get; set; }
	float DeployTime { get; set; }
	bool DisableReloadWhileSprinting { get; set; }
	float DisableZoomOnDeployTime { get; set; }
	bool InflictSelfDamage { get; set; }
	CtrRef<IFiringFunctionData> PrimaryFire { get; set; }
	/// <summary>In Havana.</summary>
	float QuickSwitchDeployTime { get; set; }
	float ReactivateCooldownTime { get; set; }
	bool ReloadWholeMags { get; set; }
	IRumbleFiringData Rumble { get; set; }
	bool ShowEnemyNametagOnAim { get; set; }
	float SupportDelayProne { get; set; }
	float SupportDelayStand { get; set; }
	bool UseAutoAiming { get; set; }
	CtrRef<IWeaponSwayData> WeaponSway { get; set; }
}
