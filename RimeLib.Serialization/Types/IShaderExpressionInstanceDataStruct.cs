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
	/// ShaderExpressionInstanceDataStruct, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IShaderExpressionInstanceDataStruct
	{
		/// <remarks>
		/// SubgraphParameterOverrides: 'ShaderExpressionSubgraphParameterValue[]' in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		IList<IShaderExpressionSubgraphParameterValue> SubgraphParameterOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Shader: 'ShaderExpressionBase' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// </remarks>
		IShaderExpressionBase? Shader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParameterOverrides: 'ShaderExpressionParameterValue[]' in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		IList<IShaderExpressionParameterValue> ParameterOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
