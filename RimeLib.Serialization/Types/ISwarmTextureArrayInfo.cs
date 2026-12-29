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
	/// SwarmTextureArrayInfo, declared in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
	/// </remarks>
	public interface ISwarmTextureArrayInfo :
		IDataContainer
	{
		/// <remarks>
		/// ShaderParameterName: 'CString' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, none in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		string ShaderParameterName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EsDynamicTextureArrayKey: 'ParamDbKeySerialized' in FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IParamDbKeySerialized EsDynamicTextureArrayKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderExpressionDynamicTextureArrayParameter: 'ShaderExpressionParameter' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IShaderExpressionParameter? ShaderExpressionDynamicTextureArrayParameter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
