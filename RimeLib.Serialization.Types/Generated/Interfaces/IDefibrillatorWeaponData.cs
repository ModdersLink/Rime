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

/// <summary>DefibrillatorWeaponData, in Havana, Venice, Warsaw.</summary>
public interface IDefibrillatorWeaponData : IWeaponData
{
	float AttackTime { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ClientSideKillInVehicles { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ClientSideRevive { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DefibActionCooldownTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FullHealthTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float InitialStartHealth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxAngleToVictimXZ { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxClientBodyDistance { get; set; }
	/// <summary>In Venice.</summary>
	float ReviveTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IDefibrillatorUpgradeWeaponData UpgradeWeaponData { get; set; }
}
