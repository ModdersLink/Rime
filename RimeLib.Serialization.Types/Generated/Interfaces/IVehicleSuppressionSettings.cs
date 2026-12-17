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

/// <summary>VehicleSuppressionSettings, in Havana, Warsaw.</summary>
public interface IVehicleSuppressionSettings : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float ReevaluateCoverDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SuppressionDistance { get; set; }
}
