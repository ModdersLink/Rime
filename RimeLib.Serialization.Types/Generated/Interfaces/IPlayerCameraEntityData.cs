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

/// <summary>PlayerCameraEntityData, in Havana, Venice, Warsaw.</summary>
public interface IPlayerCameraEntityData : ICameraEntityBaseData
{
	/// <summary>In Havana, Warsaw.</summary>
	float CameraSmoothingFactor { get; set; }
	bool ReleaseControlIfTargetLost { get; set; }
	bool ShouldTargetControllable { get; set; }
	bool ShouldTargetExtraPlayerInDoublePlayerEvent { get; set; }
	bool ShouldTargetVehicleDriverEntry { get; set; }
	uint SoldierCameraIndex { get; set; }
	TargetMode SoldierTargetMode { get; set; }
	uint VehicleCameraIndex { get; set; }
	TargetMode VehicleTargetMode { get; set; }
}
