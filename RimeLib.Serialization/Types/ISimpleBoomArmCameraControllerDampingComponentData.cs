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
	/// SimpleBoomArmCameraControllerDampingComponentData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
	/// Default of BoomArmCameraControllerDampingComponentData.MinBoomLengthMultiplier: { Variable: null, Value: -1.0 } in FC26.<br/>
	/// </remarks>
	public interface ISimpleBoomArmCameraControllerDampingComponentData :
		IBoomArmCameraControllerDampingComponentData
	{
		/// <remarks>
		/// BoomLengthDampingFactor: 'DynamicCameraFloat' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Default: { Variable: null, Value: -1.0 } in Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IDynamicCameraFloat BoomLengthDampingFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
