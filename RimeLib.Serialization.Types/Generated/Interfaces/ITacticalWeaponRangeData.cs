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

/// <summary>TacticalWeaponRangeData, in Havana.</summary>
public interface ITacticalWeaponRangeData : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	float AttacksInOpenRange { get; set; }
	/// <summary>In Havana.</summary>
	float CoverAttackRange { get; set; }
	/// <summary>In Havana.</summary>
	float MixedAttackCoverChance { get; set; }
	/// <summary>In Havana.</summary>
	float MixedAttackRange { get; set; }
	/// <summary>In Havana.</summary>
	float NoAttackRange { get; set; }
}
