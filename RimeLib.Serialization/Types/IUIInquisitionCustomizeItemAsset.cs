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
	/// UIInquisitionCustomizeItemAsset, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IUIInquisitionCustomizeItemAsset :
		IUITreeFlowAsset
	{
		/// <remarks>
		/// BackgroundTexture: 'UITextureAtlasTextureReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { AtlasTextureHash: 0, AtlasGuid: "00000000-0000-0000-0000-000000000000" } in DAI.<br/>
		/// </remarks>
		IUITextureAtlasTextureReference BackgroundTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconTexture: 'UITextureAtlasTextureReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { AtlasTextureHash: 0, AtlasGuid: "00000000-0000-0000-0000-000000000000" } in DAI.<br/>
		/// </remarks>
		IUITextureAtlasTextureReference IconTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChildListType: 'UITreeFlowChildType' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		UITreeFlowChildType ChildListType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InqCategory: 'UIInquisitionPerkCategoryType' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		UIInquisitionPerkCategoryType InqCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiredPerks: 'UIInquisitionCustomizeItemAsset[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IUIInquisitionCustomizeItemAsset?> RequiredPerks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiredPerksInCategory: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		int RequiredPerksInCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PurchasedPlotFlag: 'PlotFlagReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } } in DAI.<br/>
		/// </remarks>
		IPlotFlagReference PurchasedPlotFlag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PerkAction: 'PlotActionReference' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { ActionType: 0, ActionSchematic: null, PlotFlagReference: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } } } in DAI.<br/>
		/// </remarks>
		IPlotActionReference PerkAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAgentPerk: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool IsAgentPerk
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsRequirementStub: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool IsRequirementStub
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
