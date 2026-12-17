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

/// <summary>VeniceSoldierCustomizationAsset, in Havana, Venice, Warsaw.</summary>
public interface IVeniceSoldierCustomizationAsset : ISoldierCustomizationAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ICustomizationTable> ClassSpecializationTable { get; set; }
	/// <summary>In Havana.</summary>
	KitType KitType { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LevelUnlockGate { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> LoadoutUnlocks { get; set; }
	/// <summary>In Havana.</summary>
	uint SoldierCustomizationItemHash { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> StatsCategory { get; set; }
}
