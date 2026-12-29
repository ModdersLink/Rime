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
	/// IncludeCameraPoseMaskData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IIncludeCameraPoseMaskData :
		ICameraPoseMaskData
	{
		/// <remarks>
		/// PoseFlags: 'CameraPoseFlagsData' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { Position: false, ISO: false, UseLensBreathing: false, Up: false, FocusDistance: false, Target: false, ShutterSpeed: false, EV100: false, SensorWidth: false, Base: false, ObjectLayersMask: false, ExposureCompensation: false, SensorHeight: false, FieldOfView: false, UseCameraExposure: false, Aperture: false, NearPlane: false, UsePhysicalCamera: false, SpotMeterOffset: false, SpotMeterScale: false, FarPlane: false, FocalLength: false, AutoExposureMethod: false } in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Madden26, { ISO: false, _field_0x1cff1345: false, AutoExposureMethod: false, Position: false, FocalLength: false, ExposureCompensation: false, _field_0x92c67e5f: false, ShutterSpeed: false, SensorHeight: false, NearPlane: false, FocusDistance: false, SensorWidth: false, Base: false, SpotMeterOffset: false, Target: false, _field_0xad4dd65e: false, Aperture: false, FieldOfView: false, EV100: false, FarPlane: false, Up: false, SpotMeterScale: false, ObjectLayersMask: false } in Dingo, { Position: false, FocalLength: false, ObjectLayersMask: false, NearPlane: false, UseCameraExposure: false, AutoExposureMethod: false, ShutterSpeed: false, UseLensBreathing: false, ISO: false, Base: false, EV100: false, Aperture: false, UsePhysicalCamera: false, SpotMeterScale: false, ExposureCompensation: false, SpotMeterOffset: false, Up: false, SensorHeight: false, FocusDistance: false, Target: false, FieldOfView: false, FarPlane: false, SensorWidth: false } in Dingo_1.0.32.5, { FocalLength: false, AutoExposureMethod: false, Target: false, UseCameraExposure: false, Base: false, SensorWidth: false, NearPlane: false, Position: false, Aperture: false, UsePhysicalCamera: false, SensorHeight: false, FarPlane: false, ObjectLayersMask: false, EV100: false, SpotMeterOffset: false, Up: false, UseLensBreathing: false, ExposureCompensation: false, ISO: false, FocusDistance: false, SpotMeterScale: false, FieldOfView: false, ShutterSpeed: false } in Glacier, { SensorWidth: false, AutoExposureMethod: false, FocalLength: false, ObjectLayersMask: false, ShutterSpeed: false, Aperture: false, Base: false, UseLensBreathing: false, SpotMeterOffset: false, FocusDistance: false, ExposureCompensation: false, ISO: false, FarPlane: false, Up: false, Position: false, SpotMeterScale: false, SensorHeight: false, UsePhysicalCamera: false, NearPlane: false, UseCameraExposure: false, FieldOfView: false, EV100: false, Target: false } in Morrison, { Aperture: false, UseCameraExposure: false, UsePhysicalCamera: false, FocusDistance: false, SpotMeterScale: false, FieldOfView: false, SpotMeterOffset: false, NearPlane: false, Target: false, FarPlane: false, ShutterSpeed: false, FocalLength: false, EV100: false, Up: false, ExposureCompensation: false, Position: false, AutoExposureMethod: false, SensorWidth: false, ISO: false, SensorHeight: false, UseLensBreathing: false } in PVZGW3, { SpotMeterOffset: false, AutoExposureMethod: false, UseLensBreathing: false, Aperture: false, Position: false, ISO: false, UsePhysicalCamera: false, ObjectLayersMask: false, ExposureCompensation: false, SensorWidth: false, Up: false, FocusDistance: false, FocalLength: false, EV100: false, FieldOfView: false, UseCameraExposure: false, FarPlane: false, SpotMeterScale: false, NearPlane: false, ShutterSpeed: false, SensorHeight: false, Target: false } in Roboto, { NearPlane: false, FieldOfView: false, Up: false, FocusDistance: false, Target: false, ObjectLayersMask: false, ISO: false, ShutterSpeed: false, Position: false, AutoExposureMethod: false, ExposureCompensation: false, SensorHeight: false, UsePhysicalCamera: false, UseCameraExposure: false, Aperture: false, SensorWidth: false, UseLensBreathing: false, SpotMeterOffset: false, SpotMeterScale: false, FarPlane: false, FocalLength: false, EV100: false } in Talladega.<br/>
		/// </remarks>
		ICameraPoseFlagsData PoseFlags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
