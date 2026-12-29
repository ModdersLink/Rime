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
	/// ShaderParameterProviderComponentData, declared in Excalibur, Glacier, Kingston, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Glacier, Kingston, Roboto.<br/>
	/// </remarks>
	public interface IShaderParameterProviderComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// ShaderParameters: 'ShaderParameterProviderParameter[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IShaderParameterProviderParameter?> ShaderParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderParameterVecs: 'ShaderParameterVec4[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IShaderParameterVec4> ShaderParameterVecs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
