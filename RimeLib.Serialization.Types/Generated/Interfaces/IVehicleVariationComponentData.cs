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

/// <summary>VehicleVariationComponentData, in Havana.</summary>
public interface IVehicleVariationComponentData : IGameComponentData
{
	/// <summary>In Havana.</summary>
	int VehicleVariationIndex { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> VehicleVariations { get; set; }
}
