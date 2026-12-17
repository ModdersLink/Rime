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

/// <summary>CameraRelativeControlData, in Havana, Warsaw.</summary>
public interface ICameraRelativeControlData : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	int BrakeOutput { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CameraRelativeControlEnum CameraRelativeControl { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int CameraRelativeControl_Back { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int CameraRelativeControl_Forward { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int CameraRelativeControl_Strafe { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool CombineWithNonRelativeControls { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int ForcedMovingBodyWorldSpaceLock { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool InvertedYawInReverse { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<ICameraRelativeControlPerSpeedData> SpeedRelativeData { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int ThrottleOutput { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseCameraComponentTransform { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool VehicleRelativeForward { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool VehicleRelativeStrafe { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int YawOutput { get; set; }
}
