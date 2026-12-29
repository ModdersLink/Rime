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
	/// ItemSystemData, declared in Beyond, Excalibur, Genesis, Madden25, Madden26, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IItemSystemData :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of ItemSystemData.Inventory, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IGstItemData?&gt;: 'GstItemData[]' from Beyond, Excalibur, Talladega.<br/>
		/// IList&lt;IItemData?&gt;: 'ItemData[]' from Genesis, Madden25, Madden26, Roboto.<br/>
		/// </remarks>
		public union InventoryUnion(IList<IGstItemData?>, IList<IItemData?>);

		/// <summary>
		/// The type of ItemSystemData.Items, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IGstItemData?&gt;: 'GstItemData[]' from Beyond, Excalibur, Talladega.<br/>
		/// IList&lt;IItemData?&gt;: 'ItemData[]' from Genesis, Madden25, Madden26, Roboto.<br/>
		/// </remarks>
		public union ItemsUnion(IList<IGstItemData?>, IList<IItemData?>);

		/// <remarks>
		/// Inventory: 'GstItemData[]' in Beyond, Excalibur, Talladega, 'ItemData[]' in Genesis, Madden25, Madden26, Roboto.<br/>
		/// Flags: none in Beyond, Excalibur, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		InventoryUnion Inventory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Items: 'GstItemData[]' in Beyond, Excalibur, Talladega, 'ItemData[]' in Genesis, Madden25, Madden26, Roboto.<br/>
		/// Flags: none in Beyond, Excalibur, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		ItemsUnion Items
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Offers: 'OfferItemData[]' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IOfferItemData?> Offers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Currencies: 'CurrencyItemData[]' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<ICurrencyItemData?> Currencies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DevelopmentMode: 'Boolean' in Excalibur, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Madden25, Blittable | Homogeneous in Madden26, Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: false in Excalibur, Madden25, Talladega.<br/>
		/// </remarks>
		bool DevelopmentMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RestrictionKeys: 'Guid[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<Guid> RestrictionKeys
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RestrictionArrays: 'GuidList[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IGuidList> RestrictionArrays
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScopeKeys: 'Guid[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<Guid> ScopeKeys
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScopeArrays: 'GuidList[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IGuidList> ScopeArrays
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccountAttributes: 'AccountAttribute[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IAccountAttribute?> AccountAttributes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerboseInheritance: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable | Homogeneous in Madden26.<br/>
		/// </remarks>
		bool VerboseInheritance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
