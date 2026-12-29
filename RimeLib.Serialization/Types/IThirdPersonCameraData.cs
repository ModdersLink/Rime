///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// ThirdPersonCameraData, declared in Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IThirdPersonCameraData :
		ITargetCameraData
	{
		/// <remarks>
		/// ThirdPersonCameraSettings: 'ThirdPersonCameraSettingsData' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Walrus, Blittable in Whiteshark.<br/>
		/// Default: { PivotOffset: { x: 0.0, y: 0.0, z: 0.0 }, ParentRotationInertia: { x: 0.0, y: 0.0, z: 0.0 }, WorldFocusOffset: { x: 0.0, y: 0.0, z: 0.0 }, PitchLimits: { MaxAngle: 360.0, MinAngle: -360.0, Cushion: 10.0, CushionSoftness: 0.0, LocalMaxAngle: 45.0, LocalMinAngle: -45.0 }, YawLimits: { MaxAngle: 360.0, MinAngle: -360.0, Cushion: 10.0, CushionSoftness: 0.0, LocalMaxAngle: 45.0, LocalMinAngle: -45.0 }, YawAccInertia: { InputInertia: 0.8, NoInputInertia: 0.5 }, PitchAccInertia: { InputInertia: 0.8, NoInputInertia: 0.5 }, RollAccInertia: { InputInertia: 0.8, NoInputInertia: 0.5 }, LookAheadFocOffset: { x: 0.0, y: 0.0 }, LookAheadPosOffset: { x: 0.0, y: 0.0 }, LookAheadInertia: { x: 0.85, y: 0.85 }, YawEntryInputAction: -1498592706, PitchEntryInputAction: 109864983, RollAngle: 0.0, RotSpeed: 180.0, CamStickLength: 7.0, ParentLinearInertiaXZ: 0.0, ParentLinearInertiaY: 0.0, InvertParentForward: true, UseTransformOverride: false, InvertPitchInput: false } in Walrus, { PivotOffset: { x: 0.0, y: 0.0, z: 0.0 }, ParentRotationInertia: { x: 0.0, y: 0.0, z: 0.0 }, WorldFocusOffset: { x: 0.0, y: 0.0, z: 0.0 }, PitchLimits: { MaxAngle: 360.0, MinAngle: -360.0, Cushion: 10.0, CushionSoftness: 0.0, LocalMaxAngle: 45.0, LocalMinAngle: -45.0 }, YawLimits: { MaxAngle: 360.0, MinAngle: -360.0, Cushion: 10.0, CushionSoftness: 0.0, LocalMaxAngle: 45.0, LocalMinAngle: -45.0 }, YawEntryInputAction: -1498592706, PitchEntryInputAction: 109864983, YawAccInertia: { InputInertia: 0.8, NoInputInertia: 0.5 }, PitchAccInertia: { InputInertia: 0.8, NoInputInertia: 0.5 }, RollAccInertia: { InputInertia: 0.8, NoInputInertia: 0.5 }, RollAngle: 0.0, RotSpeed: 180.0, CamStickLength: 7.0, ParentLinearInertiaXZ: 0.0, ParentLinearInertiaY: 0.0, LookAheadFocOffset: { x: 0.0, y: 0.0 }, LookAheadPosOffset: { x: 0.0, y: 0.0 }, LookAheadInertia: { x: 0.85, y: 0.85 }, InvertParentForward: true, UseTransformOverride: false, InvertPitchInput: false } in Whiteshark.<br/>
		/// </remarks>
		IThirdPersonCameraSettingsData ThirdPersonCameraSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
