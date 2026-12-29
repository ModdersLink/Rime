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
	/// MeshComputeParameterExternalPSD, declared in Beyond, Excalibur, FC25, Glacier, Kingston, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, FC25, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
	/// Default of MeshComputeParameter.ParameterType: 1 in Beyond, Excalibur, FC25, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IMeshComputeParameterExternalPSD :
		IMeshComputeParameter
	{
		/// <remarks>
		/// ExternalOutputPSDNameHash: 'UInt32' in Beyond, Excalibur, FC25, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Talladega, Blittable in Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Excalibur, FC25, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		uint ExternalOutputPSDNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
