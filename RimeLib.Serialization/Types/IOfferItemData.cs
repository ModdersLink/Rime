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
	/// OfferItemData, declared in Excalibur, Madden25, Madden26, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IOfferItemData :
		IItemDataBase
	{
		/// <remarks>
		/// Prices: 'OfferPrices[]' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IOfferPrices> Prices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndDate: 'CString' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Excalibur, Madden25, Roboto, Talladega, none in Madden26.<br/>
		/// </remarks>
		string EndDate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Constraints: 'PurchaseConstraints[]' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IPurchaseConstraints> Constraints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Contents: 'OfferContent[]' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IOfferContent?> Contents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartDate: 'CString' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Excalibur, Madden25, Roboto, Talladega, none in Madden26.<br/>
		/// </remarks>
		string StartDate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// metaDefinitionDescription: 'CString' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Excalibur, Madden25, Roboto, Talladega, none in Madden26.<br/>
		/// </remarks>
		string metaDefinitionDescription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetSegments: 'CString[]' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<string> TargetSegments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetContainer: 'CString' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Excalibur, Madden25, Roboto, Talladega, none in Madden26.<br/>
		/// </remarks>
		string TargetContainer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Priority: 'Int32' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Madden25, Roboto, Talladega, Blittable in Madden26.<br/>
		/// </remarks>
		int Priority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// metaDefinitionEnabled: 'Boolean' in Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Madden25, Roboto, Talladega, Blittable in Madden26.<br/>
		/// </remarks>
		bool metaDefinitionEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemDefAlias: 'OfferAttribute' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IOfferAttribute ItemDefAlias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OfferDefAlias: 'OfferAttribute' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IOfferAttribute OfferDefAlias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DateRanges: 'DateRange[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IDateRange> DateRanges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// metaDefinitionVisible: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// </remarks>
		string metaDefinitionVisible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rules: 'OfferRule[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IOfferRule> Rules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// metaDefinitionPurchasable: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// </remarks>
		string metaDefinitionPurchasable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// metaDefinitionAutoPurchasable: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		bool metaDefinitionAutoPurchasable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// metaDefinitionPurchaseCountResettable: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		bool metaDefinitionPurchaseCountResettable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
