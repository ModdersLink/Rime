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

/// <summary>VehicleExitPointComponentData, in Havana, Venice, Warsaw.</summary>
public interface IVehicleExitPointComponentData : IComponentData
{
	bool CheckForVehicleOverrun { get; set; }
	Vec3 Impulse { get; set; }
	bool InheritCameraDirection { get; set; }
	int Ordinal { get; set; }
	float TerrainHeight { get; set; }
	float Velocity { get; set; }
}
