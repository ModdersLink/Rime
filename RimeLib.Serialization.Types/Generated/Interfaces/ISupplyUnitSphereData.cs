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

/// <summary>SupplyUnitSphereData, in Havana, Venice, Warsaw.</summary>
public interface ISupplyUnitSphereData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	bool ForceUseInstantRefill { get; set; }
	bool InfiniteCapacity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float InstantRefill { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxRadius { get; set; }
	float Radius { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RadiusChangeTime { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SupplierUnlock { get; set; }
	float SupplyIncSpeed { get; set; }
	float SupplyPointsCapacity { get; set; }
	float SupplyPointsRefillSpeed { get; set; }
}
