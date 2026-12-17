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

/// <summary>LockingTargetComponentData, in Havana, Warsaw.</summary>
public interface ILockingTargetComponentData : IGameComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	IAirMissileJammingData AirMissileJamming { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float HighAltitudeLockHeight { get; set; }
	/// <summary>In Havana.</summary>
	bool IsAffectedByRFJammer { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsLockable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LockingTimeMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ISmokeJammingData SmokeJamming { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseLowAltitudeHeatSignature { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IVehicleLockableInfoData VehicleLockableInfo { get; set; }
}
