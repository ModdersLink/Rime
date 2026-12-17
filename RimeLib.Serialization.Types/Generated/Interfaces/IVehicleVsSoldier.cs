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

/// <summary>VehicleVsSoldier, in Havana, Warsaw.</summary>
public interface IVehicleVsSoldier : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	IDistances Distances { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FlushOutTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int NumRepositions { get; set; }
}
