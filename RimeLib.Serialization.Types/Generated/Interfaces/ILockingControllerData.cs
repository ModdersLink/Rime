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

/// <summary>LockingControllerData, in Havana, Venice, Warsaw.</summary>
public interface ILockingControllerData : IDataContainer
{
	float AcceptanceAngle { get; set; }
	float AngleConstant { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CheckVisibilityLength { get; set; }
	float DistanceConstant { get; set; }
	float HoldStillThreshold { get; set; }
	bool IgnoreHeigthLockDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool LockInCombatAreaOnly { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool LockOnCharacters { get; set; }
	bool LockOnEmptyVehicles { get; set; }
	bool LockOnVisibleTargetsOnly { get; set; }
	bool LockOnWorldSpacePos { get; set; }
	float LockTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ILockingAndHomingData LockingWeaponData { get; set; }
	float MinimumLockTime { get; set; }
	bool PositionOnly { get; set; }
	float RayLength { get; set; }
	float ReleaseOnNewTargetTime { get; set; }
	float ReleaseTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool RequireAmmoToLock { get; set; }
	float SampleRate { get; set; }
	float Sensitivity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float UnLockTime { get; set; }
	List<IZoomLevelLockData> ZoomLevelLock { get; set; }
}
