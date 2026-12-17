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

/// <summary>HavanaAreaTriggerEntityData, in Havana.</summary>
public interface IHavanaAreaTriggerEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	float Delay { get; set; }
	/// <summary>In Havana.</summary>
	bool Enabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	LinearTransform GeometryTransform { get; set; }
	/// <summary>In Havana.</summary>
	AreaTriggerInclude Include { get; set; }
	/// <summary>In Havana.</summary>
	float InsideAreaEventRepeatTime { get; set; }
	/// <summary>In Havana.</summary>
	bool OneInsideAreaEventPerSoldier { get; set; }
	/// <summary>In Havana.</summary>
	bool OnlyTriggerForLocalPlayer { get; set; }
	/// <summary>In Havana.</summary>
	float Radius { get; set; }
	/// <summary>In Havana.</summary>
	bool ResetOnEnable { get; set; }
	/// <summary>In Havana.</summary>
	bool RunOnce { get; set; }
	/// <summary>In Havana.</summary>
	TeamId TeamOfAllies { get; set; }
	/// <summary>In Havana.</summary>
	bool TriggerOnLeaveOnDeath { get; set; }
	/// <summary>In Havana.</summary>
	bool TriggerOnLeaveOnDisable { get; set; }
	/// <summary>In Havana.</summary>
	bool TriggerOnlyOnLeave { get; set; }
	/// <summary>In Havana.</summary>
	bool UseCharacterEntity { get; set; }
	/// <summary>In Havana.</summary>
	bool UseRadiusWithGeometryTransform { get; set; }
}
