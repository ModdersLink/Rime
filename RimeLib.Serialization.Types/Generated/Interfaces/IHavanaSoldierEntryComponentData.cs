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

/// <summary>HavanaSoldierEntryComponentData, in Havana.</summary>
public interface IHavanaSoldierEntryComponentData : ISoldierEntryComponentData, ICharacterEntryComponentData
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> AIExitVehicleAnimationType { get; set; }
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new IAimingConstraintsData AimingConstraints { get; set; }
	/// <summary>In Havana.</summary>
	bool PreferWindowSeatPose { get; set; }
}
