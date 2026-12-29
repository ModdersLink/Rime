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
	/// UIHeadMorphSliderTextureParameter, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IUIHeadMorphSliderTextureParameter :
		IUIHeadMorphSliderShaderParameter
	{
		/// <remarks>
		/// Textures: 'TextureAsset[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<ITextureAsset?> Textures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
