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

/// <summary>VehicleCameraData, in Venice, Warsaw.</summary>
public interface IVehicleCameraData : ITargetCameraData
{
	/// <summary>In Venice, Warsaw.</summary>
	bool FixedAngleZ { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool FixedPosition { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 MoveToPosition { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 MoveToPositionSlopeFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float PositionFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ResetDistance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 RotationFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 TargetOffset { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 TargetOffsetSlopeFactor { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UseTerrainAdjustment { get; set; }
}
