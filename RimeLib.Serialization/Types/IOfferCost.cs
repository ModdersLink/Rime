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
	/// OfferCost, declared in Excalibur, Madden25, Madden26, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IOfferCost
	{
		/// <summary>
		/// The type of OfferCost.Item, which differs between games.
		/// </summary>
		/// <remarks>
		/// IGstItemData?: 'GstItemData' from Excalibur, Talladega.<br/>
		/// IItemData?: 'ItemData' from Madden25, Madden26, Roboto.<br/>
		/// </remarks>
		public union ItemUnion(IGstItemData?, IItemData?);

		/// <remarks>
		/// ps4EntitlementId: 'CString' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Excalibur, Madden25, Roboto, Talladega, none in Madden26.<br/>
		/// Default: "" in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		string ps4EntitlementId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// pcEntitlementId: 'CString' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Excalibur, Madden25, Roboto, Talladega, none in Madden26.<br/>
		/// Default: "" in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		string pcEntitlementId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// xoneEntitlementId: 'CString' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Excalibur, Madden25, Roboto, Talladega, none in Madden26.<br/>
		/// Default: "" in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		string xoneEntitlementId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrencyItem: 'CurrencyItemData' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		ICurrencyItemData? CurrencyItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Item: 'GstItemData' in Excalibur, Talladega, 'ItemData' in Madden25, Madden26, Roboto.<br/>
		/// Flags: none in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		ItemUnion Item
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StoreItemId: 'CString' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Excalibur, Madden25, Roboto, Talladega, none in Madden26.<br/>
		/// Default: "" in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		string StoreItemId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CostType: 'OfferCostType' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Madden25, Roboto, Talladega, Blittable in Madden26.<br/>
		/// Default: 0 in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		OfferCostType CostType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Cost: 'Int32' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Madden25, Roboto, Talladega, Blittable in Madden26.<br/>
		/// Default: 0 in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		int Cost
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
