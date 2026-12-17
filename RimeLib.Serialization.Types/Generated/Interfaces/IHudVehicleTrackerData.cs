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

/// <summary>HudVehicleTrackerData, in Venice.</summary>
public interface IHudVehicleTrackerData : IUIPartData
{
	/// <summary>In Venice.</summary>
	float DistanceIconShrinkFactor { get; set; }
	/// <summary>In Venice.</summary>
	IEdgePointerData EdgePointer { get; set; }
	/// <summary>In Venice.</summary>
	bool EnableEdgePointers { get; set; }
	/// <summary>In Venice.</summary>
	UIHudIcon EnemyTrackerIcon { get; set; }
	/// <summary>In Venice.</summary>
	UIHudIcon FriendlyTrackerIcon { get; set; }
	/// <summary>In Venice.</summary>
	float HeatSensitivity { get; set; }
	/// <summary>In Venice.</summary>
	float IconSize { get; set; }
	/// <summary>In Venice.</summary>
	UIHudIcon LaserPaintedVehicleTrackerIcon { get; set; }
	/// <summary>In Venice.</summary>
	float MaxDistance { get; set; }
	/// <summary>In Venice.</summary>
	UIHudIcon MissileLockTrackerIcon { get; set; }
	/// <summary>In Venice.</summary>
	UIHudIcon MissileTrackerIcon { get; set; }
	/// <summary>In Venice.</summary>
	UIHudIcon OutsideScreenTrackerIcon { get; set; }
	/// <summary>In Venice.</summary>
	float RadarSensitivity { get; set; }
	/// <summary>In Venice.</summary>
	IVehicleTrackerRenderTargetData RenderTargetData { get; set; }
	/// <summary>In Venice.</summary>
	bool ShowTracker { get; set; }
	/// <summary>In Venice.</summary>
	bool TrackLaserPaintedObjects { get; set; }
	/// <summary>In Venice.</summary>
	bool TrackOnlyUsedVehicles { get; set; }
	/// <summary>In Venice.</summary>
	bool UseCameraComponentTransform { get; set; }
	/// <summary>In Venice.</summary>
	bool UseTrackerSignatures { get; set; }
}
