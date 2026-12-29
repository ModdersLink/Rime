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
	/// WriteVec4CameraControllerData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IWriteVec4CameraControllerData :
		ICameraControllerData
	{
		/// <remarks>
		/// InputVec4: 'DynamicCameraVec4' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { Value: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, Variable: null } in Beyond, Dingo, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, Talladega, { Value: { X: 0.0, Y: 0.0, Z: 0.0, w: 0.0 }, Variable: null } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IDynamicCameraVec4 InputVec4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputVec4: 'CameraVec4Asset' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		ICameraVec4Asset? OutputVec4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'Vec4' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in PVZGW3, Roboto.<br/>
		/// </remarks>
		IVec4 Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
