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

/// <summary>VehicleParachuteComponentData, in Venice.</summary>
public interface IVehicleParachuteComponentData : IComponentData
{
	/// <summary>In Venice.</summary>
	IVehicleParachuteBinding Binding { get; set; }
	/// <summary>In Venice.</summary>
	bool DropParachuteOnUndeploy { get; set; }
	/// <summary>In Venice.</summary>
	float TimeInvisibleAfterSpawn { get; set; }
	/// <summary>In Venice.</summary>
	float UndeployTime { get; set; }
	/// <summary>In Venice.</summary>
	int VehicleType { get; set; }
}
