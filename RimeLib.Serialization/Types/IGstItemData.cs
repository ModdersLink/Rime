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
	/// GstItemData, declared in Beyond, Excalibur, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, Talladega.<br/>
	/// </remarks>
	public interface IGstItemData :
		IDataContainerPolicyAsset,
		IItemDataBase
	{
		/// <remarks>
		/// SortedScope: 'ItemDataId[]' in Beyond, Excalibur, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, Talladega.<br/>
		/// </remarks>
		IList<IItemDataId> SortedScope
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SortedRestrictions: 'ItemDataId[]' in Beyond, Excalibur, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, Talladega.<br/>
		/// </remarks>
		IList<IItemDataId> SortedRestrictions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubItems: 'GstItemData[]' in Beyond, Excalibur, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, Talladega.<br/>
		/// </remarks>
		IList<IGstItemData?> SubItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemUI: 'ItemUiMetaData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		new IItemUiMetaData? ItemUI
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalItems: 'GstItemData[]' in Beyond, Excalibur, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, Talladega.<br/>
		/// </remarks>
		IList<IGstItemData?> AdditionalItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Id: 'ItemDataId' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// </remarks>
		new IItemDataId Id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Quantity: 'Int32' in Beyond, Excalibur, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Talladega.<br/>
		/// </remarks>
		int Quantity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SellPrice: 'Int32' in Beyond, Excalibur, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Talladega.<br/>
		/// </remarks>
		int SellPrice
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BuyPrice: 'Int32' in Beyond, Excalibur, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Talladega.<br/>
		/// </remarks>
		int BuyPrice
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Purchasable: 'Boolean' in Beyond, Excalibur, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Talladega.<br/>
		/// </remarks>
		bool Purchasable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Optional: 'Boolean' in Beyond, Excalibur, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Talladega.<br/>
		/// </remarks>
		bool Optional
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Deprecated: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// </remarks>
		new bool Deprecated
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sellable: 'Boolean' in Beyond, Excalibur, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Talladega.<br/>
		/// </remarks>
		bool Sellable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsConsumable: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// </remarks>
		bool IsConsumable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
