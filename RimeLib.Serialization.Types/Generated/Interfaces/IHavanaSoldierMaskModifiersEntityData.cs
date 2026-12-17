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

/// <summary>HavanaSoldierMaskModifiersEntityData, in Havana.</summary>
public interface IHavanaSoldierMaskModifiersEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	float BreakInKitModifier { get; set; }
	/// <summary>In Havana.</summary>
	bool DisableInterrogation { get; set; }
	/// <summary>In Havana.</summary>
	float FireResistanceModifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	float InterrogationSpeedMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	float MaxHealthMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	float MeleeDamageMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana.</summary>
	float RegenDelayModMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	float WeaponMagMultiplier { get; set; }
}
