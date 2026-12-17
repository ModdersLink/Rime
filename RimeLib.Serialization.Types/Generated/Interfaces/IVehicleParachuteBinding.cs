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

/// <summary>VehicleParachuteBinding, in Venice.</summary>
public interface IVehicleParachuteBinding : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	IAntRef Enabled { get; set; }
	/// <summary>In Venice.</summary>
	IAntRef VehicleType { get; set; }
}
