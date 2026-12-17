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

/// <summary>MobilityData, in Havana, Venice, Warsaw.</summary>
public interface IMobilityData : IDataContainer
{
	/// <summary>In Venice.</summary>
	float MaxSpeed { get; set; }
	/// <summary>In Venice.</summary>
	bool Use3DWaypoints { get; set; }
}
