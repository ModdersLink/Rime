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

/// <summary>SoldierTactics, in Havana, Warsaw.</summary>
public interface ISoldierTactics : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IAttackSettings> Attack { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> BackOutSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IChargeSettings> Charge { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ICloseCombatSettings> CloseCombat { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> DefendAreaSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IEngageSettings EngageSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IFleeSettings> Flee { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IHideSettings> Hide { get; set; }
	/// <summary>In Havana.</summary>
	IPreCombatSettings PreCombatSettings { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> RepositionFire { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SideStepFire { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ISquadEngageSettings> SquadEngageSettings { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SquadItemSupportSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ISquadMovementSettings> SquadMovement { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ThrowGrenadeSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IVehicleSettings> Vehicle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IVehicleSuppressionSettings VehicleSuppressionSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IWeaponSuppressionSettings WeaponSuppressionSettings { get; set; }
}
