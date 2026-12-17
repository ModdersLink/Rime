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

/// <summary>VehicleSettings, in Havana, Warsaw.</summary>
public interface IVehicleSettings : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	float DistanceToVehicle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DistanceVehicleToHuman { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IMoveSettings> MoveSettings { get; set; }
}
