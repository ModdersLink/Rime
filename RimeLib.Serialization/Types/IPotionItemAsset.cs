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
	/// PotionItemAsset, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// Default of StackedItemAsset.Category: 7 in DAI.<br/>
	/// </remarks>
	public interface IPotionItemAsset :
		IStackedItemAsset
	{
		/// <remarks>
		/// CardImage: 'TextureAsset' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ITextureAsset? CardImage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PotionAbility: 'BWActivatedAbility' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBWActivatedAbility? PotionAbility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PotionMaxStackSizeStat: 'BWStat' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBWStat? PotionMaxStackSizeStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PotionMaxStackSizeFlag: 'PlotFlagReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } } in DAI.<br/>
		/// </remarks>
		IPlotFlagReference PotionMaxStackSizeFlag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BaseHerbCosts: 'PotionHerbCost[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IPotionHerbCost> BaseHerbCosts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpgradeHerbCosts: 'PotionUpgradeHerbCosts[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IPotionUpgradeHerbCosts> UpgradeHerbCosts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MPID: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		int MPID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequirementClasses: 'PartyMemberClassType[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<PartyMemberClassType> RequirementClasses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsShared: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool IsShared
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsMappable: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: true in DAI.<br/>
		/// </remarks>
		bool IsMappable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
