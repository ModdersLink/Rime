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

/// <summary>EncounterZoneConfig, in Havana.</summary>
public interface IEncounterZoneConfig : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	byte MaxNPCs { get; set; }
	/// <summary>In Havana.</summary>
	string NPCIdentifier { get; set; }
	/// <summary>In Havana.</summary>
	bool PreferCover { get; set; }
	/// <summary>In Havana.</summary>
	byte Priority { get; set; }
	/// <summary>In Havana.</summary>
	bool RequireConditionA { get; set; }
	/// <summary>In Havana.</summary>
	bool RequireConditionB { get; set; }
	/// <summary>In Havana.</summary>
	bool RequireSMG { get; set; }
	/// <summary>In Havana.</summary>
	WeaponAnimBaseSetEnum RequiredWeapon1 { get; set; }
	/// <summary>In Havana.</summary>
	WeaponAnimBaseSetEnum RequiredWeapon2 { get; set; }
	/// <summary>In Havana.</summary>
	byte Zone { get; set; }
}
