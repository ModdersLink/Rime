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

/// <summary>ForceUnlockEntityData, in Havana.</summary>
public interface IForceUnlockEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> Clues { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	List<IForceCustomizeLoadoutNameData> ForceCustomizeLoadoutNames { get; set; }
	/// <summary>In Havana.</summary>
	List<ICustomizableWeaponForceUnlocks> ForcePopulateLoadout { get; set; }
	/// <summary>In Havana.</summary>
	List<IForceWeaponUnlockAsset> ForceWeaponUnlockAsset { get; set; }
	/// <summary>In Havana.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> Unlocks { get; set; }
}
