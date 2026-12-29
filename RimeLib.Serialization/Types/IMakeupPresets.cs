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
	/// MakeupPresets, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IMakeupPresets :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// PresetIcon: 'TextureBaseAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ITextureBaseAsset? PresetIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureParams: 'ShaderTextureParameter[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IShaderTextureParameter> TextureParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PresetParam: 'ShaderParameter' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IShaderParameter? PresetParam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderVecParams: 'ShaderVecParameter[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IShaderVecParameter> ShaderVecParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClassificationMask: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 8191 in Morrison.<br/>
		/// </remarks>
		uint ClassificationMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
