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
	/// ShaderExpressionInterfaceParameter, declared in Beyond, Excalibur, Kingston, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IShaderExpressionInterfaceParameter
	{
		/// <remarks>
		/// ParamType: 'TypeInfoRef' in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Default: { Asset: null, TypeInfo: null } in Beyond, Excalibur, Kingston, Talladega, { TypeInfo: null, Asset: null } in Morrison.<br/>
		/// </remarks>
		ITypeInfoRef ParamType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'CString' in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Default: "" in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Direction: 'ExpressionPortDirection' in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Default: 0 in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		ExpressionPortDirection Direction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
