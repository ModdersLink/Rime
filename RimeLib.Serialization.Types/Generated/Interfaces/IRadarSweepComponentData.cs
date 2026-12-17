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

/// <summary>RadarSweepComponentData, in Havana, Venice, Warsaw.</summary>
public interface IRadarSweepComponentData : IComponentData
{
	float ControllableSpeedThreshold { get; set; }
	float ControllableSweepInterval { get; set; }
	float ControllableSweepRadius { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ExcludeSoldiers { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ExcludeVehicles { get; set; }
	float MineSweepInterval { get; set; }
	float MineSweepRadius { get; set; }
	bool SweepForControllables { get; set; }
	bool SweepForMines { get; set; }
}
