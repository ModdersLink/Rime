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

/// <summary>UavCameraData, in Havana, Venice, Warsaw.</summary>
public interface IUavCameraData : ITargetCameraData
{
	IUavCameraPointData CenterPoint { get; set; }
	IUavCameraPointData FocusPoint { get; set; }
	float Fov { get; set; }
	float RotationSpeed { get; set; }
	List<ICameraSineCurveData> RotationSpeedCurve { get; set; }
	float UpWeightDistance { get; set; }
	float ViewAngle { get; set; }
	List<ICameraSineCurveData> ViewAngleCurve { get; set; }
	float ViewDistance { get; set; }
	List<ICameraSineCurveData> ViewDistanceCurve { get; set; }
	float ZoomDelay { get; set; }
	float ZoomFov { get; set; }
	float ZoomTransitionTime { get; set; }
}
