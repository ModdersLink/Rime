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

/// <summary>VehicleSirenComponentData, in Havana.</summary>
public interface IVehicleSirenComponentData : IGameComponentData
{
	/// <summary>In Havana.</summary>
	int NumInitialVariations { get; set; }
	/// <summary>In Havana.</summary>
	int NumVariations { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Sound { get; set; }
}
