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

/// <summary>VehicleRadioComponentData, in Havana.</summary>
public interface IVehicleRadioComponentData : IGameComponentData
{
	/// <summary>In Havana.</summary>
	float PositionX { get; set; }
	/// <summary>In Havana.</summary>
	float PositionY { get; set; }
	/// <summary>In Havana.</summary>
	float PositionZ { get; set; }
	/// <summary>In Havana.</summary>
	int RadioInputAction { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> VehicleRadioAsset { get; set; }
}
