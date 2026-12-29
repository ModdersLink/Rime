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
	/// GpuGrapParamUiDropdown, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IGpuGrapParamUiDropdown :
		IGpuGraphParamUiBase
	{
		/// <remarks>
		/// values: 'GpuGraphDropdownValues[]' in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IGpuGraphDropdownValues> values
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Values: 'GpuGraphDropdownValues[]' in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IList<IGpuGraphDropdownValues> Values
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
