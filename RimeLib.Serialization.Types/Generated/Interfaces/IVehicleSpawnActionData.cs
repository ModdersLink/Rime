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

/// <summary>VehicleSpawnActionData, in Warsaw.</summary>
public interface IVehicleSpawnActionData : ICommanderActionBaseData
{
	/// <summary>In Warsaw.</summary>
	CtrRef<IPrefabBlueprint> LandVehiclePrefabBlueprint { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IPrefabBlueprint> SeaVehiclePrefabBlueprint { get; set; }
}
