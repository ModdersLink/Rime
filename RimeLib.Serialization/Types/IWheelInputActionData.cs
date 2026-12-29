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
	/// WheelInputActionData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW3, Roboto, Talladega, Walrus.<br/>
	/// </remarks>
	public interface IWheelInputActionData :
		IAxesInputActionData
	{
		/// <remarks>
		/// Button: 'InputDeviceWheelButtons' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Incom, Kingston, Madden25, Madden26, Morrison, NFS12, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Genesis, Incom, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, none in NFS12.<br/>
		/// Default: 37 in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Morrison, Talladega, 38 in Excalibur, Genesis, Incom, NFS12, PVZGW3, Walrus, 33 in Roboto.<br/>
		/// </remarks>
		InputDeviceWheelButtons Button
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlternativeButton: 'InputDeviceWheelButtons' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 38 in Excalibur.<br/>
		/// </remarks>
		InputDeviceWheelButtons AlternativeButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PS3AlternativeButton: 'InputDeviceWheelButtons' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 33 in Roboto.<br/>
		/// </remarks>
		InputDeviceWheelButtons PS3AlternativeButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
