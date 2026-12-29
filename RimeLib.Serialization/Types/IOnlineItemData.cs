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
	/// OnlineItemData, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IOnlineItemData :
		IDataContainer
	{
		/// <remarks>
		/// RewardName: 'LocalizedString' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		ILocalizedString? RewardName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponAttachmentIdData: 'AbilityUpgradeIdData' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IAbilityUpgradeIdData? WeaponAttachmentIdData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterKitAppearanceSkinIdData: 'CharacterKitAppearanceSkinIdData' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		ICharacterKitAppearanceSkinIdData? CharacterKitAppearanceSkinIdData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SellData: 'SellItemData' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// Default: { MarketplaceOfferId: "", GainedCurrency: 0, Skillpoint: 49, GainedAmount: 0 } in Walrus.<br/>
		/// </remarks>
		ISellItemData SellData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemId: 'CString' in Walrus.<br/>
		/// Flags: LayoutImmutable in Walrus.<br/>
		/// Default: "" in Walrus.<br/>
		/// </remarks>
		string ItemId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssetId: 'UInt32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0 in Walrus.<br/>
		/// </remarks>
		uint AssetId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemType: 'OnlineItemType' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0 in Walrus.<br/>
		/// </remarks>
		OnlineItemType ItemType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Skillpoint: 'WSClass' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 49 in Walrus.<br/>
		/// </remarks>
		WSClass Skillpoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RarityType: 'RarityType' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0 in Walrus.<br/>
		/// </remarks>
		RarityType RarityType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Amount: 'Int32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0 in Walrus.<br/>
		/// </remarks>
		int Amount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsDuplicateToSlot: 'Int32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: -1 in Walrus.<br/>
		/// </remarks>
		int IsDuplicateToSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpgradeFromRarityType: 'RarityType' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0 in Walrus.<br/>
		/// </remarks>
		RarityType UpgradeFromRarityType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkinIndex: 'Int32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0 in Walrus.<br/>
		/// </remarks>
		int SkinIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsUpgrade: 'Boolean' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: false in Walrus.<br/>
		/// </remarks>
		bool IsUpgrade
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
