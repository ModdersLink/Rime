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

/// <summary>ArtilleryStrikeWeaponData, in Venice, Warsaw.</summary>
public interface IArtilleryStrikeWeaponData : IWeaponData
{
	/// <summary>In Venice, Warsaw.</summary>
	float AimingCameraFov { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float AimingCameraHeight { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float AimingCameraOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	IArtilleryDispersionData ArtilleryDispersion { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ITargetCameraData> Camera { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float DelayBeforeAimingCamera { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EnableCameraRotation { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool EnableProjectileTrails { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float FireCameraTime { get; set; }
	/// <summary>In Venice.</summary>
	bool FireProjectileFromWeapon { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool IncreaseSpawnHeightWithDistance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MaxRandomSpawnHeight { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float MaxStrikeDistance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float SpawnHeight { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float SpawnHeightMultiplier { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float StrikeCameraFov { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float StrikeCameraHeight { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float StrikeCameraOffset { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float StrikeCameraTime { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float StrikeRadius { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ValidMaxAngle { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ValidMaxDistance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ValidMinDistance { get; set; }
}
