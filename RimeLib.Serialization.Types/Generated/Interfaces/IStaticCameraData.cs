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

/// <summary>StaticCameraData, in Havana, Venice, Warsaw.</summary>
public interface IStaticCameraData : ITargetCameraData
{
	bool AccumulateInput { get; set; }
	int AverageFilterFrames { get; set; }
	List<Vec3> DownCurve { get; set; }
	float DownPitchAngle { get; set; }
	List<Vec3> LeftCurve { get; set; }
	float LeftYawAngle { get; set; }
	RefArray<ICameraLoosePartPhysicsData> LoosePartPhysics { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool MergeLeftAndRightCurves { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool MergeUpAndDownCurves { get; set; }
	bool MirrorHorizontalCurves { get; set; }
	bool MirrorVerticalCurves { get; set; }
	float PitchSensitivityNonZoomed { get; set; }
	float PitchSensitivityZoomed { get; set; }
	bool ResetAccumulatedInputOnViewChange { get; set; }
	List<Vec3> RightCurve { get; set; }
	float RightYawAngle { get; set; }
	List<Vec3> UpCurve { get; set; }
	float UpPitchAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WorldSpaceLockEfficiencyPitch { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WorldSpaceLockEfficiencyYaw { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float WorldSpaceLockEfficiencyYawAway { get; set; }
	float YawSensitivityNonZoomed { get; set; }
	float YawSensitivityZoomed { get; set; }
}
