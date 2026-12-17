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

/// <summary>GunnerSpottingTrackerData, in Venice.</summary>
public interface IGunnerSpottingTrackerData : IHudTrackerData
{
	/// <summary>In Venice.</summary>
	UIHudIcon SpottedInfantryIcon { get; set; }
	/// <summary>In Venice.</summary>
	UIHudIcon SpottedVehicleIcon { get; set; }
}
