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
	/// SwarmExpressionShaderMaterialVariation, declared in FC26, Glacier, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC26, Glacier, Madden26.<br/>
	/// </remarks>
	public interface ISwarmExpressionShaderMaterialVariation
	{
		/// <remarks>
		/// MaterialOverride: 'ShaderExpressionInstanceDataStruct' in FC26, Glacier, Madden26.<br/>
		/// Flags: none in FC26, Glacier, Madden26.<br/>
		/// Default: { Shader: null } in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IShaderExpressionInstanceDataStruct MaterialOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Material: 'MeshMaterial' in FC26, Glacier, Madden26.<br/>
		/// Flags: none in FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IMeshMaterial? Material
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialExpressionShader: 'ShaderExpressionInstanceDataStruct' in FC26, Glacier.<br/>
		/// Flags: none in FC26, Glacier.<br/>
		/// Default: { Shader: null } in FC26, Glacier.<br/>
		/// </remarks>
		IShaderExpressionInstanceDataStruct MaterialExpressionShader
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
