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

/// <summary>UICustomize3DModelEntityData, in Warsaw.</summary>
public interface IUICustomize3DModelEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Warsaw.</summary>
	int CurrentSlot { get; set; }
	/// <summary>In Warsaw.</summary>
	int CurrentState { get; set; }
	/// <summary>In Warsaw.</summary>
	int CurrentTab { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Warsaw.</summary>
	float GamepadZoomSpeed { get; set; }
	/// <summary>In Warsaw.</summary>
	float MouseRotationSpeed { get; set; }
	/// <summary>In Warsaw.</summary>
	float MouseZoomSpeed { get; set; }
	/// <summary>In Warsaw.</summary>
	float NetworkThrottleTimer { get; set; }
	/// <summary>In Warsaw.</summary>
	int NextSlot { get; set; }
	/// <summary>In Warsaw.</summary>
	int NextState { get; set; }
	/// <summary>In Warsaw.</summary>
	int NextTab { get; set; }
	/// <summary>In Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Warsaw.</summary>
	float RotAroundCameraY { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 SoldierOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 SoldierRotation { get; set; }
	/// <summary>In Warsaw.</summary>
	float SoldierRotationSpeed { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 VehicleOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 VehicleRotation { get; set; }
	/// <summary>In Warsaw.</summary>
	float VehicleRotationSpeed { get; set; }
	/// <summary>In Warsaw.</summary>
	float WeaponAccessoryPivotLerpSpeed { get; set; }
	/// <summary>In Warsaw.</summary>
	float WeaponMaxAngleY { get; set; }
	/// <summary>In Warsaw.</summary>
	float WeaponMaxAngleZ { get; set; }
	/// <summary>In Warsaw.</summary>
	float WeaponMinAngleY { get; set; }
	/// <summary>In Warsaw.</summary>
	float WeaponRotationLerpSpeed { get; set; }
	/// <summary>In Warsaw.</summary>
	float WeaponRotationSpeed { get; set; }
	/// <summary>In Warsaw.</summary>
	float WeaponScreenWidthPercent { get; set; }
	/// <summary>In Warsaw.</summary>
	float WeaponStartRotY { get; set; }
	/// <summary>In Warsaw.</summary>
	float WeaponStartRotZ { get; set; }
}
