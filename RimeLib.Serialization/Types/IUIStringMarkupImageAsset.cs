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
	/// UIStringMarkupImageAsset, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IUIStringMarkupImageAsset :
		IUIStringMarkupAsset
	{
		/// <remarks>
		/// Image: 'UIStringMarkupImageData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { ImageType: 1, Texture: null, AtlasTexture: { AtlasTextureHash: 0, AtlasGuid: "00000000-0000-0000-0000-000000000000" }, VAlign: 0, RelativeSize: 100, Width: -1, Height: -1, VSpace: 0, HSpace: 0, OnDemandTexturePath: "", UseFontRelativeSize: true } in DAI.<br/>
		/// </remarks>
		IUIStringMarkupImageData Image
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
