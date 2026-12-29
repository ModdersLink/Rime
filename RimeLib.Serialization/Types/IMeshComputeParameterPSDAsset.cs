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
	/// MeshComputeParameterPSDAsset, declared in Beyond, Excalibur, FC25, Glacier, Kingston, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, FC25, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
	/// Default of MeshComputeParameter.ParameterType: 1 in Beyond, Excalibur, FC25, Glacier, Kingston, Madden25, Talladega.<br/>
	/// </remarks>
	public interface IMeshComputeParameterPSDAsset :
		IMeshComputeParameter
	{
		/// <remarks>
		/// ParameterValue: 'PSDAsset' in Beyond, Excalibur, FC25, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IPSDAsset? ParameterValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NodeResource: 'ResourceRef' in Beyond, Excalibur, FC25, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Talladega, none in Glacier, Madden26.<br/>
		/// </remarks>
		ResourceRef NodeResource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
