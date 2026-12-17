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

/// <summary>CustomizableWeaponForceUnlocks, in Havana.</summary>
public interface ICustomizableWeaponForceUnlocks : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Accessory { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Barrel { get; set; }
	/// <summary>In Havana.</summary>
	TeamId Faction { get; set; }
	/// <summary>In Havana.</summary>
	ForceUnlockKitId Kit { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Optic { get; set; }
	/// <summary>In Havana.</summary>
	ForceUnlockProfileId Profile { get; set; }
	/// <summary>In Havana.</summary>
	uint Template { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> UnderBarrel { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Weapon { get; set; }
	/// <summary>In Havana.</summary>
	ForceUnlockWeaponSlotId WeaponSlot { get; set; }
}
