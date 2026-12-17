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

/// <summary>VehicleHealthComponentData, in Havana, Warsaw.</summary>
public interface IVehicleHealthComponentData : IControllableHealthComponentData
{
	/// <summary>In Warsaw.</summary>
	bool AlternateFakeImmortalDamageCalc { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ForceMinDamageAngleRadius { get; set; }
}
