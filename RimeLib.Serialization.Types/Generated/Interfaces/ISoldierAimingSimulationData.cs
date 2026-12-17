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

/// <summary>SoldierAimingSimulationData, in Havana, Venice, Warsaw.</summary>
public interface ISoldierAimingSimulationData : IGameDataContainer
{
	CtrRef<ISoldierAimAssistData> AimAssist { get; set; }
	float AimingRange { get; set; }
	IAimingPoseData CrouchPose { get; set; }
	float FovDelayTime { get; set; }
	float FovTransitionTime { get; set; }
	float LockAimToTargetSpeed { get; set; }
	/// <summary>In Havana.</summary>
	float MeleeTakedownLockAimToTargetSpeed { get; set; }
	RefArray<IAimerModifierData> Modifiers { get; set; }
	IAimingPoseData PronePose { get; set; }
	bool ReturnToZoomAfterReload { get; set; }
	IAimingPoseData StandPose { get; set; }
	RefArray<IZoomLevelData> ZoomLevels { get; set; }
	float ZoomTransitionTime { get; set; }
	List<IZoomLevelSpecificTransitionTime> ZoomTransitionTimeArray { get; set; }
}
