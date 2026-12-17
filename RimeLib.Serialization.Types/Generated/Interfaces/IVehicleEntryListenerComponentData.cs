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

/// <summary>VehicleEntryListenerComponentData, in Havana, Venice, Warsaw.</summary>
public interface IVehicleEntryListenerComponentData : IComponentData
{
	int AnimationEntitySpacePriority { get; set; }
	float AnimationWheelTransformDelay { get; set; }
	IVehicleCameraControlBinding VehicleCameraControl { get; set; }
	IVehicleEntryListenerBinding VehicleEntryListener { get; set; }
}
