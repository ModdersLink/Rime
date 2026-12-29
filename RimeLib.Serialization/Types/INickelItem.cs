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
	/// NickelItem, declared in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface INickelItem
	{
		/// <summary>
		/// The type of NickelItem.DimeId, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Excalibur, Incom, PVZGW3, Roboto, Talladega.<br/>
		/// string: 'CString' from PVZGW2.<br/>
		/// </remarks>
		public union DimeIdUnion(uint, string);

		/// <summary>
		/// The type of NickelItem.Id, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Excalibur, Incom, PVZGW3, Roboto, Talladega.<br/>
		/// string: 'CString' from PVZGW2.<br/>
		/// </remarks>
		public union IdUnion(uint, string);

		/// <remarks>
		/// LocalizedDescription: 'NickelItemLocalizedString[]' in Excalibur, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IList<INickelItemLocalizedString> LocalizedDescription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PriceString: 'CString' in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Default: "" in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		string PriceString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomFields: 'NickelItemCustomField[]' in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IList<INickelItemCustomField> CustomFields
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrencyCode: 'CString' in Excalibur, Roboto.<br/>
		/// Flags: LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: "" in Excalibur, Roboto.<br/>
		/// </remarks>
		string CurrencyCode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayName: 'CString' in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Default: "" in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		string DisplayName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalizedDisplayName: 'NickelItemLocalizedString[]' in Excalibur, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IList<INickelItemLocalizedString> LocalizedDisplayName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Description: 'CString' in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Default: "" in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		string Description
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OriginalPriceString: 'CString' in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Default: "" in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		string OriginalPriceString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DimeId: 'UInt32' in Excalibur, Incom, PVZGW3, Roboto, Talladega, 'CString' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Incom, PVZGW3, Roboto, Talladega, LayoutImmutable in PVZGW2.<br/>
		/// Default: 0 in Excalibur, Incom, PVZGW3, Roboto, Talladega, "" in PVZGW2.<br/>
		/// </remarks>
		DimeIdUnion DimeId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Id: 'UInt32' in Excalibur, Incom, PVZGW3, Roboto, Talladega, 'CString' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Incom, PVZGW3, Roboto, Talladega, LayoutImmutable in PVZGW2.<br/>
		/// Default: 0 in Excalibur, Incom, PVZGW3, Roboto, Talladega, "" in PVZGW2.<br/>
		/// </remarks>
		IdUnion Id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListPrice: 'Int32' in Excalibur, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, PVZGW3, Roboto, Talladega.<br/>
		/// Default: 0 in Excalibur, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		int ListPrice
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Price: 'Int32' in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Default: 0 in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		int Price
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConsumableCount: 'Int32' in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Default: 0 in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		int ConsumableCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Consumable: 'Boolean' in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Default: false in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool Consumable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// isPurchasble: 'Boolean' in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Default: false in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool isPurchasble
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// isPurchased: 'Boolean' in Excalibur, Incom, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Incom, PVZGW3, Roboto, Talladega.<br/>
		/// Default: false in Excalibur, Incom, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool isPurchased
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// isInstalled: 'Boolean' in Excalibur, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, PVZGW3, Roboto, Talladega.<br/>
		/// Default: false in Excalibur, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool isInstalled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BonusConsumableCount: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		int BonusConsumableCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BonusConsumable: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool BonusConsumable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
