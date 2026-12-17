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

/// <summary>AirRadarData, in Venice.</summary>
public interface IAirRadarData : IUIPartData
{
	/// <summary>In Venice.</summary>
	UIHudIcon CenterIcon { get; set; }
	/// <summary>In Venice.</summary>
	UIHudIcon EastIcon { get; set; }
	/// <summary>In Venice.</summary>
	UIHudIcon EnemyIcon { get; set; }
	/// <summary>In Venice.</summary>
	UIHudIcon FriendlyIcon { get; set; }
	/// <summary>In Venice.</summary>
	float HeatSensitivity { get; set; }
	/// <summary>In Venice.</summary>
	UIHudIcon LaserPaintedIcon { get; set; }
	/// <summary>In Venice.</summary>
	UIHudIcon MissileIcon { get; set; }
	/// <summary>In Venice.</summary>
	UIHudIcon NorthIcon { get; set; }
	/// <summary>In Venice.</summary>
	float RadarRange { get; set; }
	/// <summary>In Venice.</summary>
	float RadarSensitivity { get; set; }
	/// <summary>In Venice.</summary>
	UIHudIcon SouthIcon { get; set; }
	/// <summary>In Venice.</summary>
	ISubScreenData SubScreen { get; set; }
	/// <summary>In Venice.</summary>
	bool TrackLaserPaintedObjects { get; set; }
	/// <summary>In Venice.</summary>
	bool TrackOnlyUsedVehicles { get; set; }
	/// <summary>In Venice.</summary>
	bool UseCameraComponentTransform { get; set; }
	/// <summary>In Venice.</summary>
	UIHudIcon WestIcon { get; set; }
}
