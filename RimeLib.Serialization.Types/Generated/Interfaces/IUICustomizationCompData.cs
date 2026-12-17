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

/// <summary>UICustomizationCompData, in Havana, Venice, Warsaw.</summary>
public interface IUICustomizationCompData : IUIComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	float GamepadZoomSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MouseRotationSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MouseZoomSpeed { get; set; }
	float NetworkThrottleTimer { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RotAroundCameraY { get; set; }
	Vec3 SoldierOffset { get; set; }
	Vec3 SoldierRotation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SoldierRotationSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 VehicleOffset { get; set; }
	Vec3 VehicleRotation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VehicleRotationSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WeaponAccessoryPivotLerpSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WeaponMaxAngleY { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WeaponMaxAngleZ { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WeaponMinAngleY { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WeaponRotationLerpSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WeaponRotationSpeed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WeaponScreenWidthPercent { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WeaponStartRotY { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WeaponStartRotZ { get; set; }
}
