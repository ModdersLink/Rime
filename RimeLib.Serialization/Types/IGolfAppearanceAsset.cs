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
	/// GolfAppearanceAsset, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfAppearanceAsset :
		IAsset
	{
		/// <remarks>
		/// ItemAppearance: 'AppearanceItemData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IAppearanceItemData? ItemAppearance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Thumbnail: 'TextureAsset' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		ITextureAsset? Thumbnail
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssetType: 'GolfAppearanceAssetType' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		GolfAppearanceAssetType AssetType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
