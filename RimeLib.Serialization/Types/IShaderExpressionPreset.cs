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
	/// ShaderExpressionPreset, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
	/// </remarks>
	public interface IShaderExpressionPreset :
		IShaderExpressionBase,
		IShaderExpressionBaseParamOverrides
	{
		/// <summary>
		/// The type of ShaderExpressionPreset.Parent, which differs between games.
		/// </summary>
		/// <remarks>
		/// IShaderExpressionInstanceDataStruct: 'ShaderExpressionInstanceDataStruct' from Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// IShaderExpressionBase?: 'ShaderExpressionBase' from Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union ParentUnion(IShaderExpressionInstanceDataStruct, IShaderExpressionBase?);

		/// <remarks>
		/// Parent: 'ShaderExpressionInstanceDataStruct' in Beyond, Excalibur, Kingston, Morrison, Talladega, 'ShaderExpressionBase' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { SubgraphParameterOverrides: null, Shader: null, ParameterOverrides: null } in Beyond, Excalibur, Kingston, Talladega, { SubgraphParameterOverrides: null, ParameterOverrides: null, Shader: null } in Morrison.<br/>
		/// </remarks>
		ParentUnion Parent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
