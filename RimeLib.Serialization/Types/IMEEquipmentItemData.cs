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
	/// MEEquipmentItemData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of ItemData.IsStackable: false in Contact.<br/>
	/// Default of ItemData.CountsOnInventorySpace: true in Contact.<br/>
	/// </remarks>
	public interface IMEEquipmentItemData :
		IItemData
	{
		/// <remarks>
		/// BaseStats: 'BWStatElement[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IBWStatElement> BaseStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stats: 'BWStatAggragationElement[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IBWStatAggragationElement> Stats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DestroyLoot: 'LootDropObject' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ILootDropObject? DestroyLoot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatusEffectsAppliedOnEquip: 'BWTimeline[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IBWTimeline?> StatusEffectsAppliedOnEquip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResearchProjectRef: 'MECraftingResearchProjectItemData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMECraftingResearchProjectItemData? ResearchProjectRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TierValue: 'IntegerProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IIntegerProvider? TierValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanEquip: 'BoolProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBoolProvider? CanEquip
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
