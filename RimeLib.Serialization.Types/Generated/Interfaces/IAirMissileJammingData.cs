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

/// <summary>AirMissileJammingData, in Havana, Venice, Warsaw.</summary>
public interface IAirMissileJammingData : IEbxSerializable
{
	bool EnableAirMissileJamming { get; set; }
	float JammingTime { get; set; }
	float MaxRadius { get; set; }
	float MaxTurnSpeed { get; set; }
	float MinRadius { get; set; }
	float MinTurnSpeed { get; set; }
	float Phi { get; set; }
	float QuietModeProbability { get; set; }
	float QuietModeTime { get; set; }
	float Theta { get; set; }
	float TurnCalculationTime { get; set; }
	float UpdateJammingPositionTime { get; set; }
}
