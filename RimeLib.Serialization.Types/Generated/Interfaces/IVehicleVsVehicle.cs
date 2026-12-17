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

/// <summary>VehicleVsVehicle, in Havana, Warsaw.</summary>
public interface IVehicleVsVehicle : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	IDistances Distances { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float KeepFocusWhileSearchingTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SearchTime { get; set; }
}
