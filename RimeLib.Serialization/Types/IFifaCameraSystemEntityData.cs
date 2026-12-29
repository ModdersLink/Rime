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
	/// FifaCameraSystemEntityData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IFifaCameraSystemEntityData :
		IBCCameraSystemBaseData
	{
		/// <remarks>
		/// CameraDataConfig: 'CameraDataConfig' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { CameraOverrides: null, GameplayCameras: null, ReplayCameras: null, UICaptureCameras: null } in FC25.<br/>
		/// </remarks>
		ICameraDataConfig CameraDataConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultPhysicalCameraBody: 'CameraBodyPreset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICameraBodyPreset? DefaultPhysicalCameraBody
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultPhysicalCameraLens: 'CameraLensPreset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICameraLensPreset? DefaultPhysicalCameraLens
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DCamPhysicalCameraLensList: 'CameraLensPreset[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<ICameraLensPreset?> DCamPhysicalCameraLensList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicalCameraLensList: 'CameraLensPreset[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<ICameraLensPreset?> PhysicalCameraLensList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
