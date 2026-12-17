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

/// <summary>AIVehicleTypes, in Venice, Warsaw.</summary>
public interface IAIVehicleTypes : IAsset
{
	/// <summary>In Venice.</summary>
	RefArray<IBehaviourData> Goals { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IBehaviourData> Intents { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IAIVehicleBehaviourData> VehicleTypes { get; set; }
}
