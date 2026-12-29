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
	/// PhotoModeControllerEntityData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IPhotoModeControllerEntityData :
		IEntityData
	{
		/// <remarks>
		/// ButtonMappings: 'PhotoModeButtonMappings' in Genesis, Roboto.<br/>
		/// Flags: Blittable in Genesis, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { ControlCameraInput: 15, CameraThrottleInput: 118, CameraStrafeInput: 117, CameraHeightDownInput: 116, CameraHeightUpInput: 115, CameraYawInput: 121, CameraPitchInput: 120, CameraZoomInInput: 161, CameraZoomOutInput: 162, CameraRollLeftInput: 163, CameraRollRightInput: 164, MenuUpInput: 2, MenuDownInput: 3, MenuLeftInput: 4, MenuRightInput: 5, ShowHideFiltersInput: 89, BackInput: 92 } in Genesis, { CameraRollRightInput: 1348521964, CameraRollLeftInput: 690691511, CameraStrafeInput: 105005383, CameraYawInput: 1725679496, CameraHeightDownInput: -1612928757, CameraZoomInInput: 1199597385, CameraPitchInput: 1725679497, CameraThrottleInput: 105005597, CameraHeightUpInput: 105004956, CameraZoomOutInput: 690968670, ControlCameraInput: 784055950 } in Roboto.<br/>
		/// </remarks>
		IPhotoModeButtonMappings ButtonMappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
