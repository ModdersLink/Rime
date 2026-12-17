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

/// <summary>SurroundingGeometryEntityData, in Havana, Venice, Warsaw.</summary>
public interface ISurroundingGeometryEntityData : IEntityData
{
	CtrRef<IAllowedVehiclesData> AllowedVehicleList { get; set; }
	CtrRef<ICombatAreaTriggerEntityData> CombatArea { get; set; }
	uint CombatAreaIndex { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	bool Enabled { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	/// <summary>In Venice.</summary>
	LinearTransform Transform { get; set; }
}
