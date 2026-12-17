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

/// <summary>BFVehicleCombatEntityData, in Havana, Warsaw.</summary>
public interface IBFVehicleCombatEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 ActualLocation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool AllowFireWhileFollowing { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CombatSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsVehicleTarget { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 LastKnownLocation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PatrolSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IVehicleCombatSettings> Settings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TimeSinceVisible { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UsePathFinding { get; set; }
}
