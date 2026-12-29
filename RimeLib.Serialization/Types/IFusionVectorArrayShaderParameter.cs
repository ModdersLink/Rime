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
	/// FusionVectorArrayShaderParameter, declared in Beyond, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Talladega.<br/>
	/// </remarks>
	public interface IFusionVectorArrayShaderParameter :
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
		/// Values: 'Vec4[]' in Beyond, Talladega.<br/>
		/// Flags: none in Beyond, Talladega.<br/>
		/// </remarks>
		IList<IVec4> Values
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
