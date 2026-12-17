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

/// <summary>HotwireVehicleTrackerEntityData, in Havana.</summary>
public interface IHotwireVehicleTrackerEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	float CaptureTime { get; set; }
	/// <summary>In Havana.</summary>
	float DrivingIconPulseTime { get; set; }
	/// <summary>In Havana.</summary>
	bool Enabled { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana.</summary>
	string SpeedUpMultiplierName { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SpeedupUnlockAsset { get; set; }
	/// <summary>In Havana.</summary>
	float TailDistanceThreshold { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> VehicleIconBehavior { get; set; }
	/// <summary>In Havana.</summary>
	string VehicleIconLabel { get; set; }
	/// <summary>In Havana.</summary>
	string VehicleIconName { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 VehicleIconOffset { get; set; }
	/// <summary>In Havana.</summary>
	string VehicleIconText { get; set; }
	/// <summary>In Havana.</summary>
	float VelocityThreshold { get; set; }
}
