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

/// <summary>VehicleHealthZoneData, in Havana, Venice, Warsaw.</summary>
public interface IVehicleHealthZoneData : IEbxSerializable
{
	float DamageAngleMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ICurve2D> DamageAngleMultiplierCurve { get; set; }
	float MaxHealth { get; set; }
	float MaxShieldHealth { get; set; }
	float MinDamageAngle { get; set; }
	bool UseDamageAngleCalculation { get; set; }
	/// <summary>In Havana.</summary>
	float VehicleDamageMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VerticalFactor { get; set; }
}
