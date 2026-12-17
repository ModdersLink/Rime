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

/// <summary>SoldierEntryComponentData, in Havana, Venice, Warsaw.</summary>
public interface ISoldierEntryComponentData : IEntryComponentData
{
	/// <summary>In Havana.</summary>
	bool AIRespectYawConstraints { get; set; }
	IAimingConstraintsData AimingConstraints { get; set; }
	/// <summary>In Venice.</summary>
	bool AlignConstraintsToEntity { get; set; }
	/// <summary>In Havana.</summary>
	bool AllowPoseChanges { get; set; }
	/// <summary>In Havana.</summary>
	bool AllowRagdollFromWindowPose { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 AnimationAccelerationMultiplier { get; set; }
	CtrRef<IAntEnumeration> AntEntryEnumeration { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> AntWindowPoseEntryEnumeration { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ClampSoldierOffsetToBoundingBox { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ClampSoldierYOffsetToFloor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool HideVehicleHud { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool LeaveSoldierInPlace { get; set; }
	/// <summary>In Havana.</summary>
	float SitToWindowTransitionTime { get; set; }
	/// <summary>In Havana.</summary>
	float WindowPoseMaxPitch { get; set; }
	/// <summary>In Havana.</summary>
	float WindowPoseMaxYaw { get; set; }
	/// <summary>In Havana.</summary>
	float WindowPoseMinPitch { get; set; }
	/// <summary>In Havana.</summary>
	float WindowPoseMinYaw { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 WindowSeat1pOff { get; set; }
	/// <summary>In Havana.</summary>
	float WindowToSitTransitionTime { get; set; }
	/// <summary>In Havana.</summary>
	bool WoldspaceAimLock { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAimingWorldSpaceLockEfficiencyData WorldSpaceLockEfficiency { get; set; }
}
