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
	/// CustomizationSkinInfo, declared in PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW3.<br/>
	/// </remarks>
	public interface ICustomizationSkinInfo :
		IDataContainer
	{
		/// <remarks>
		/// VisualCustomizationSetAsset: 'VisualCustomizationSetAsset' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IVisualCustomizationSetAsset? VisualCustomizationSetAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkinIcon: 'TextureBaseAsset' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		ITextureBaseAsset? SkinIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkinIconThumbnail: 'TextureBaseAsset' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		ITextureBaseAsset? SkinIconThumbnail
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockInfo: 'CustomizationUnlockInfo' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		ICustomizationUnlockInfo? UnlockInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NonSelectableVisualCategories: 'CustomizationVisualCategoryInfo[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<ICustomizationVisualCategoryInfo?> NonSelectableVisualCategories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkinDesc: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "" in PVZGW3.<br/>
		/// </remarks>
		string SkinDesc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkinId: 'UInt32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		uint SkinId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkinName: 'CString' in PVZGW3.<br/>
		/// Flags: LayoutImmutable in PVZGW3.<br/>
		/// Default: "" in PVZGW3.<br/>
		/// </remarks>
		string SkinName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkinRarity: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		int SkinRarity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
