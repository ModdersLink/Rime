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

/// <summary>WaypointData, in Havana, Venice, Warsaw.</summary>
public interface IWaypointData : IDataContainer
{
	int SchematicsNameHash { get; set; }
	bool UseClientsPosition { get; set; }
}
