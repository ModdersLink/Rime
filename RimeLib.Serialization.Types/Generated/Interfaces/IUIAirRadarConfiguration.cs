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

/// <summary>UIAirRadarConfiguration, in Havana, Warsaw.</summary>
public interface IUIAirRadarConfiguration : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float HeatSensitivity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RadarSensitivity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool TrackLaserPaintedObjects { get; set; }
}
