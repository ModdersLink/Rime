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
	/// OfferContent, declared in Casablanca, Excalibur, Madden25, Madden26, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, ValueType in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IOfferContent :
		IDataContainer
	{
		/// <summary>
		/// The type of OfferContent.Item, which differs between games.
		/// </summary>
		/// <remarks>
		/// IGstItemData?: 'GstItemData' from Excalibur, Talladega.<br/>
		/// IItemData?: 'ItemData' from Madden25, Madden26, Roboto.<br/>
		/// </remarks>
		public union ItemUnion(IGstItemData?, IItemData?);

		/// <remarks>
		/// DefinitionType: 'OfferDefinitionType' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		OfferDefinitionType DefinitionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Count: 'Int32' in Casablanca, Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Excalibur, Madden25, Roboto, Talladega, Blittable in Madden26.<br/>
		/// Default: 1 in Casablanca, 0 in Excalibur, Madden25, Madden26, Roboto.<br/>
		/// </remarks>
		int Count
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrencyType: 'CatalogCurrencyType' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		CatalogCurrencyType CurrencyType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Unlock: 'UnlockAssetBase' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IUnlockAssetBase? Unlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Assignment: 'AwardData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IAwardData? Assignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DogTag: 'AdvancedDogTagData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IAdvancedDogTagData? DogTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrencyShipment: 'CurrencyShipment' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		ICurrencyShipment? CurrencyShipment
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
	}
}
