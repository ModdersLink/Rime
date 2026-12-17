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

/// <summary>ScannerWeaponData, in Havana.</summary>
public interface IScannerWeaponData : IWeaponData
{
	/// <summary>In Havana.</summary>
	float AnalysisFOVPercentage { get; set; }
	/// <summary>In Havana.</summary>
	float AnalysisFailureTime { get; set; }
	/// <summary>In Havana.</summary>
	float AnalysisLockTime { get; set; }
	/// <summary>In Havana.</summary>
	float AnalysisMinOverlapFactor { get; set; }
	/// <summary>In Havana.</summary>
	float AnalysisSoldierHeadRadius { get; set; }
	/// <summary>In Havana.</summary>
	float AnalyzeBoxScreenPercent { get; set; }
	/// <summary>In Havana.</summary>
	float AnalyzeMaxSoldierFacing { get; set; }
	/// <summary>In Havana.</summary>
	float AnalyzeMinSoldierFacingPercent { get; set; }
	/// <summary>In Havana.</summary>
	bool AutoZoomEnabled { get; set; }
	/// <summary>In Havana.</summary>
	bool AutoZoomManualControl { get; set; }
	/// <summary>In Havana.</summary>
	float LockSelectionWhenZoomChangesFor { get; set; }
	/// <summary>In Havana.</summary>
	float MaxScanRange { get; set; }
	/// <summary>In Havana.</summary>
	float MaxZoomTransitionTime { get; set; }
	/// <summary>In Havana.</summary>
	float MinZoomTransitionTime { get; set; }
	/// <summary>In Havana.</summary>
	float NOSelectionDelaysUnZoomFor { get; set; }
	/// <summary>In Havana.</summary>
	float NarrowFov { get; set; }
	/// <summary>In Havana.</summary>
	float NarrowFovLookSpeedMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	float NoLosTrackTime { get; set; }
	/// <summary>In Havana.</summary>
	float ScannableBoundsMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	float SecondsPerAutoZoomInFovDegree { get; set; }
	/// <summary>In Havana.</summary>
	float SecondsPerAutoZoomOutFovDegree { get; set; }
	/// <summary>In Havana.</summary>
	float SecondsPerManualZoomInFovDegree { get; set; }
	/// <summary>In Havana.</summary>
	float SecondsPerManualZoomOutFovDegree { get; set; }
	/// <summary>In Havana.</summary>
	float SelectionChangeDelaysZoomFor { get; set; }
	/// <summary>In Havana.</summary>
	float SelectionMinCosAngle { get; set; }
	/// <summary>In Havana.</summary>
	float TagDecayTime { get; set; }
	/// <summary>In Havana.</summary>
	float TagProgressDecayTime { get; set; }
	/// <summary>In Havana.</summary>
	float TagTime { get; set; }
	/// <summary>In Havana.</summary>
	float WideFov { get; set; }
	/// <summary>In Havana.</summary>
	float WideFovLookSpeedMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	float XrayDistance { get; set; }
	/// <summary>In Havana.</summary>
	bool ZoomFullManualControl { get; set; }
	/// <summary>In Havana.</summary>
	float ZoomSecondsMouseScrolling { get; set; }
	/// <summary>In Havana.</summary>
	int ZoomSteps { get; set; }
}
