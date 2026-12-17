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

/// <summary>SoldierSettings, in Havana, Warsaw.</summary>
public interface ISoldierSettings : ISystemSettings
{
	/// <summary>In Havana, Warsaw.</summary>
	uint MaxNumberDroppedPickups { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint MaxVisiblePickupWeapons { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<ISoldierWeaponSwitchingData> SoldierWeaponSwitching { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SoldierWeaponSwitchingMP { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SoldierWeaponSwitchingSP { get; set; }
}
