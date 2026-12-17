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

/// <summary>AreaTriggerEntityData, in Havana, Venice, Warsaw.</summary>
public interface IAreaTriggerEntityData : ITriggerEntityData
{
	/// <summary>In Havana.</summary>
	bool AllowTriggerFromVehicles { get; set; }
	LinearTransform GeometryTransform { get; set; }
	AreaTriggerInclude Include { get; set; }
	float InsideAreaEventRepeatTime { get; set; }
	bool OneInsideAreaEventPerSoldier { get; set; }
	float Radius { get; set; }
	bool ResetOnEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	TeamId TeamOfAllies { get; set; }
	bool TriggerOnLeaveOnDeath { get; set; }
	bool TriggerOnLeaveOnDisable { get; set; }
	bool TriggerOnlyOnLeave { get; set; }
	bool UseCharacterEntity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseRadiusWithGeometryTransform { get; set; }
}
