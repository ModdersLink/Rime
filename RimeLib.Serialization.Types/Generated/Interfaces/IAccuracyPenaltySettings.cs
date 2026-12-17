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

/// <summary>AccuracyPenaltySettings, in Havana, Warsaw.</summary>
public interface IAccuracyPenaltySettings : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float CrouchMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MovingVehicleMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MovingVehicleSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ProneMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SprintMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SprintSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VehicleStillMultiplier { get; set; }
}
