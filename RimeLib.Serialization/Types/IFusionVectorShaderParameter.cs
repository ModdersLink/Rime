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
	/// FusionVectorShaderParameter, declared in Beyond, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Talladega.<br/>
	/// </remarks>
	public interface IFusionVectorShaderParameter :
		IDataContainer
	{
		/// <remarks>
		/// ParameterName: 'CString' in Beyond, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, Talladega.<br/>
		/// Default: "" in Beyond, Talladega.<br/>
		/// </remarks>
		string ParameterName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'Vec4' in Beyond, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Talladega.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Beyond, Talladega.<br/>
		/// </remarks>
		IVec4 Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParameterType: 'ShaderParameterType' in Beyond, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Talladega.<br/>
		/// Default: 0 in Beyond, Talladega.<br/>
		/// </remarks>
		ShaderParameterType ParameterType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
