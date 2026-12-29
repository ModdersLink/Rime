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
	/// MeshComputeParameterPSDWrapAsset, declared in Beyond, Excalibur, FC25, Glacier, Kingston, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, FC25, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
	/// Default of MeshComputeParameter.ParameterType: 1 in Beyond, Excalibur, FC25, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IMeshComputeParameterPSDWrapAsset :
		IMeshComputeParameter
	{
		/// <remarks>
		/// ParameterValue: 'PSDWrapAsset' in Beyond, Excalibur, FC25, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IPSDWrapAsset? ParameterValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
