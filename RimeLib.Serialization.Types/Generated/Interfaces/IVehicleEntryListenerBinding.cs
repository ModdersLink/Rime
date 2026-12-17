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

/// <summary>VehicleEntryListenerBinding, in Havana, Venice, Warsaw.</summary>
public interface IVehicleEntryListenerBinding : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	IAntRef AntVehicleInWindowSeat { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef AntVehicleSwitchSeatPose { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef ExitVehicleEnd { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef ExitedVehicle { get; set; }
	IAntRef InOpenEntry { get; set; }
	IAntRef InVehicle { get; set; }
	IAntRef InVehicleRetrigger { get; set; }
	IAntRef VehicleEntryChooserIndex { get; set; }
	IAntRef VehicleEntryFire { get; set; }
	IAntRef VehicleEntryForceX { get; set; }
	IAntRef VehicleEntryForceY { get; set; }
	IAntRef VehicleEntryForceZ { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef VehicleEntryId { get; set; }
	IAntRef VehicleEntryIndex { get; set; }
	IAntRef VehicleEntryIndexUpdated { get; set; }
	IAntRef VehicleEntryPitch { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef VehicleEntryRelativeYaw { get; set; }
	IAntRef VehicleEntryRoll { get; set; }
	IAntRef VehicleEntryRotation { get; set; }
	IAntRef VehicleEntryYaw { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef VehicleExitAnimationType { get; set; }
	IAntRef VehicleOpenEntryIndex { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef VehicleWindowEntryIndex { get; set; }
}
