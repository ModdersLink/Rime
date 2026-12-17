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

/// <summary>SupplyData, in Havana, Venice, Warsaw.</summary>
public interface ISupplyData : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	float ExcludeDamagedSoldierTime { get; set; }
	bool ExcludeSelf { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ExcludeSoldierIfInMelee { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ExcludeSoldiersUnderwater { get; set; }
	/// <summary>In Warsaw.</summary>
	float ExcludeSuppressedSoldierTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ExclusionTimeout { get; set; }
	bool SupplySoldiers { get; set; }
	/// <summary>In Havana.</summary>
	bool SupplySoldiersInVehicles { get; set; }
	bool SupplyVehicles { get; set; }
	bool TeamSpecific { get; set; }
}
