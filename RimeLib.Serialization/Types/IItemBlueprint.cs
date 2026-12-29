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
	/// ItemBlueprint, declared in Beyond, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, DAI, Morrison.<br/>
	/// </remarks>
	public interface IItemBlueprint :
		IObjectBlueprint,
		IBlueprint
	{
		/// <remarks>
		/// UIGroups: 'StatKeyGroup[]' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IList<IStatKeyGroup?> UIGroups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UITags: 'UIItemComparisonTag[]' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IList<IUIItemComparisonTag?> UITags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Appearance: 'ObjectBlueprint' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IObjectBlueprint? Appearance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariationLinks: 'VariationLink[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IVariationLink> VariationLinks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClothInstances: 'ClothAssetInstance[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IClothAssetInstance?> ClothInstances
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClothAppearances: 'ObjectBlueprint[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IObjectBlueprint?> ClothAppearances
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TintOverrides: 'AppearanceTintSet' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IAppearanceTintSet? TintOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReuseClothInstances: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: true in DAI.<br/>
		/// </remarks>
		bool ReuseClothInstances
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeGen3Appearances: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool IncludeGen3Appearances
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
