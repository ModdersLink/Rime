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
	/// ItemData, declared in Contact, Genesis, Madden25, Madden26, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Genesis, Madden25, Madden26, Roboto.<br/>
	/// </remarks>
	public interface IItemData :
		IDataContainerPolicyAsset,
		IItemDataBase
	{
		/// <summary>
		/// The type of ItemData.SortedScope, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;Guid&gt;: 'Guid[]' from Genesis.<br/>
		/// IList&lt;IItemDataId&gt;: 'ItemDataId[]' from Madden25, Madden26, Roboto.<br/>
		/// </remarks>
		public union SortedScopeUnion(IList<Guid>, IList<IItemDataId>);

		/// <summary>
		/// The type of ItemData.SortedRestrictions, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;Guid&gt;: 'Guid[]' from Genesis.<br/>
		/// IList&lt;IItemDataId&gt;: 'ItemDataId[]' from Madden25, Madden26, Roboto.<br/>
		/// </remarks>
		public union SortedRestrictionsUnion(IList<Guid>, IList<IItemDataId>);

		/// <remarks>
		/// MaxStackSize: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? MaxStackSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemHash: 'UInt32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		uint ItemHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClassHash: 'UInt32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		uint ClassHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemType: 'ItemType' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 17 in Contact.<br/>
		/// </remarks>
		ItemType ItemType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayName: 'LocalizedStringReference' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { StringId: 0 } in Contact.<br/>
		/// </remarks>
		ILocalizedStringReference DisplayName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Description: 'LocalizedStringReference' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { StringId: 0 } in Contact.<br/>
		/// </remarks>
		ILocalizedStringReference Description
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TradeValueProvider: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? TradeValueProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Appearance: 'MEItemAppearanceData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMEItemAppearanceData? Appearance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UIAppearance: 'MEItemAppearanceData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMEItemAppearanceData? UIAppearance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemLevel: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: -1 in Contact.<br/>
		/// </remarks>
		int ItemLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayTexture: 'TextureAsset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ITextureAsset? DisplayTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UIRarity: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		int UIRarity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UITypeIcon: 'TextureAsset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ITextureAsset? UITypeIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// dlcInstallPackage: 'SuperbundleInstallPackage' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ISuperbundleInstallPackage? dlcInstallPackage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsStackable: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool IsStackable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CountsOnInventorySpace: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool CountsOnInventorySpace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanPlayerSell: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool CanPlayerSell
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanPlayerBuy: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool CanPlayerBuy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsItemUnique: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool IsItemUnique
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPlotItem: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool IsPlotItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HideInInventory: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HideInInventory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceUseDisplayTexture: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool ForceUseDisplayTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Id: 'ItemDataId' in Genesis.<br/>
		/// Flags: Blittable in Genesis.<br/>
		/// Default: { Id: 0 } in Genesis.<br/>
		/// </remarks>
		new IItemDataId Id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UI: 'UiMetaData' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// Default: { TextureID: "", LongNameId: "", MediumNameId: "", ShortNameId: "", DescriptionId: "" } in Genesis.<br/>
		/// </remarks>
		IUiMetaData UI
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubItems: 'ItemData[]' in Genesis, Madden25, Madden26, Roboto.<br/>
		/// Flags: none in Genesis, Madden25, Madden26, Roboto.<br/>
		/// </remarks>
		IList<IItemData?> SubItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalItems: 'ItemData[]' in Genesis, Madden25, Madden26, Roboto.<br/>
		/// Flags: none in Genesis, Madden25, Madden26, Roboto.<br/>
		/// </remarks>
		IList<IItemData?> AdditionalItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Quantity: 'Int32' in Genesis, Madden25, Madden26, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Madden25, Roboto, Blittable in Madden26.<br/>
		/// Default: 1 in Genesis.<br/>
		/// </remarks>
		int Quantity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InventoryOwnershipLevel: 'InventoryOwnershipLevelType' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0 in Genesis.<br/>
		/// </remarks>
		InventoryOwnershipLevelType InventoryOwnershipLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BuyPrice: 'Int32' in Genesis, Madden25, Madden26, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Madden25, Roboto, Blittable in Madden26.<br/>
		/// Default: 200 in Genesis.<br/>
		/// </remarks>
		int BuyPrice
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SellPrice: 'Int32' in Genesis, Madden25, Madden26, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Madden25, Roboto, Blittable in Madden26.<br/>
		/// Default: 100 in Genesis.<br/>
		/// </remarks>
		int SellPrice
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SortedScope: 'Guid[]' in Genesis, 'ItemDataId[]' in Madden25, Madden26, Roboto.<br/>
		/// Flags: none in Genesis, Madden25, Madden26, Roboto.<br/>
		/// </remarks>
		SortedScopeUnion SortedScope
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SortedRestrictions: 'Guid[]' in Genesis, 'ItemDataId[]' in Madden25, Madden26, Roboto.<br/>
		/// Flags: none in Genesis, Madden25, Madden26, Roboto.<br/>
		/// </remarks>
		SortedRestrictionsUnion SortedRestrictions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Deprecated: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: false in Genesis.<br/>
		/// </remarks>
		new bool Deprecated
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiresOwner: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: true in Genesis.<br/>
		/// </remarks>
		bool RequiresOwner
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsesScope: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: false in Genesis.<br/>
		/// </remarks>
		bool UsesScope
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Purchasable: 'Boolean' in Genesis, Madden25, Madden26, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Madden25, Roboto, Blittable in Madden26.<br/>
		/// Default: true in Genesis.<br/>
		/// </remarks>
		bool Purchasable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Optional: 'Boolean' in Genesis, Madden25, Madden26, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Madden25, Roboto, Blittable in Madden26.<br/>
		/// Default: false in Genesis.<br/>
		/// </remarks>
		bool Optional
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sellable: 'Boolean' in Madden25, Madden26, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Roboto, Blittable in Madden26.<br/>
		/// </remarks>
		bool Sellable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
