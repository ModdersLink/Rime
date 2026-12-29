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
	/// UIPotionCraftingScreenAsset, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IUIPotionCraftingScreenAsset :
		IUILocalizedScreenAsset
	{
		/// <remarks>
		/// PotionCategories: 'PotionCategoryData[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IPotionCategoryData> PotionCategories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
