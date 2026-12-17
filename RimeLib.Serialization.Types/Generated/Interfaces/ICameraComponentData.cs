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

/// <summary>CameraComponentData, in Havana, Venice, Warsaw.</summary>
public interface ICameraComponentData : IComponentData
{
	CtrRef<IAlternateCameraViewData> AlternateView { get; set; }
	bool AlternateViewEnabled { get; set; }
	CtrRef<ITargetCameraData> Camera { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ICameraRelativeControlData> CameraRelativeControlConfig { get; set; }
	CtrRef<ICameraComponentSoundData> CameraSoundData { get; set; }
	Vec3 CameraTransitionPos { get; set; }
	float CameraTransitionTime { get; set; }
	bool EnableCameraMesh { get; set; }
	float FieldOfView { get; set; }
	float ForceFieldOfView { get; set; }
	float FreezeHeight { get; set; }
	/// <summary>In Venice.</summary>
	bool IgnoreOwnerOrientation { get; set; }
	bool IsFirstPerson { get; set; }
	uint MeshParentComponentNumber { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool OverrideFreelookEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float OverrideFreelookPitch { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float OverrideFreelookYaw { get; set; }
	bool ReceiveImpulsesAsThirdPerson { get; set; }
	IRegularCameraViewData RegularView { get; set; }
	ISoldierAnimatedCameraData SoldierAnimatedCamera { get; set; }
	IStanceCameraData StanceData { get; set; }
	bool UseCameraTransition { get; set; }
}
