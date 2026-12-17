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

/// <summary>VehicleInputTweakData, in Venice, Warsaw.</summary>
public interface IVehicleInputTweakData : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	VehicleInputTweakType InputTweakType { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MaxSpeed { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MaxSpeedScale { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MinSpeed { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MinSpeedScale { get; set; }
}
