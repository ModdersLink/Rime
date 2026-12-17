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

/// <summary>BFVehicleBehaviorEntityData, in Havana, Warsaw.</summary>
public interface IBFVehicleBehaviorEntityData : IBFParameterEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	int EntryIndex { get; set; }
	/// <summary>In Havana.</summary>
	bool FollowHumanDriver { get; set; }
	/// <summary>In Havana.</summary>
	bool PreventAllVehicleUsage { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool PreventVehicleUsage { get; set; }
}
