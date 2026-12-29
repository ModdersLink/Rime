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
	/// BaseMaterial, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBaseMaterial :
		IStackedItemAsset
	{
		/// <remarks>
		/// ShaderParams: 'ShaderParameterVector[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IShaderParameterVector> ShaderParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureParams: 'TextureShaderParameter[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<ITextureShaderParameter> TextureParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
