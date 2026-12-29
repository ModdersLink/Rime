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
	/// UIStringMarkupInputAssetData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in DAI.<br/>
	/// </remarks>
	public interface IUIStringMarkupInputAssetData
	{
		/// <remarks>
		/// Platform: 'GamePlatform' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		GamePlatform Platform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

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

		/// <remarks>
		/// Text: 'LocalizedStringReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { StringId: 0 } in DAI.<br/>
		/// </remarks>
		ILocalizedStringReference Text
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAlternateData: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool IsAlternateData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
