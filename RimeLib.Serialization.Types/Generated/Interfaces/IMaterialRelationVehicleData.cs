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

/// <summary>MaterialRelationVehicleData, in Havana, Venice, Warsaw.</summary>
public interface IMaterialRelationVehicleData : IPhysicsMaterialRelationPropertyData
{
	CtrRef<IEffectBlueprint> ChassiEffect { get; set; }
	CtrRef<IEffectBlueprint> GroundEffect { get; set; }
	CtrRef<IEffectBlueprint> TrackEffect { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> WheelDamagedEffect { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> WheelDestroyedEffect { get; set; }
	CtrRef<IEffectBlueprint> WheelEffect { get; set; }
}
