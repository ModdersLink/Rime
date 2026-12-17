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

/// <summary>VehicleLockableInfoData, in Havana, Venice, Warsaw.</summary>
public interface IVehicleLockableInfoData : IEbxSerializable
{
	float HeatSignature { get; set; }
	float LowAltitudeHeatSignature { get; set; }
	float LowAltitudeHeight { get; set; }
	float RadarSignature { get; set; }
}
