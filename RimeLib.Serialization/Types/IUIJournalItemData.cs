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
	/// UIJournalItemData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IUIJournalItemData :
		IUIJournalContentData
	{
		/// <remarks>
		/// ItemData: 'LiteItemData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { BundleRef: { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { InitialSize: 0, HeapType: -644799530, AllowGrow: true } }, Parents: null, AutoLoadBundles: null, ParentBlueprintBundleReference: null, Name: "", ContainsControllable: false }, AltItemDescCondition2: null, IntelPrerequisiteInfos: null, IntelModifierInfos: null, StaticInfusions: null, DisplayStats: null, Icon: null, DescriptionArray: null, RootCraftingItemDataId: 0, ValidGearSubtypes: null, AltItemDescCondition: null, ValidArchetypes: null, ItemDataId: 0, StaticTags: { Tags: null }, PartSlots: null, CustomizationPointMap: null, LootNotificationTextureId: "", ItemPrerequisites: null, UICooldownFunction: null, IconQunari: null, BlueprintPath: "", AttachSlotsInt: null, UICoreStats: null, LargeImage: null, PreviewMovie: null, LootShelfNotificationTextureId: "", HudIconQunari: null, HudIcon: null, ItemDescArgs: null, AttachSlots: null, ItemGuid: "00000000-0000-0000-0000-000000000000", ValidGearSlotForPart: -1, VariantType: -1, Rarity: 0, MaxCooldown: 0.0, ItemSubtype: 0, PersistenceDefinitionId: 0, AltItemDesc: { StringId: 0 }, CollectibleId: 0, Rank: 0, ItemDescQunari: { StringId: 0 }, PatchKey: 0, GearSubtype: 0, RankMultiplier: 0.0, AltItemDesc2: { StringId: 0 }, HowAcquired: { StringId: 0 }, ComboType: 0, ItemNameQunari: { StringId: 0 }, ItemDesc: { StringId: 0 }, SubTypeDisplayName: { StringId: 0 }, MaxLevel: 0, ShortDesc: { StringId: 0 }, MinRarity: 0, MinLevel: 0, JournalId: { Id: 0 }, ItemName: { StringId: 0 }, ItemType: 0, ResourceCost: 0.0, MaxRarity: 0, RarityOverridePropertyId: 0, EnableLateInstall: false, IsUnique: false, IsDefaultItem: false, PromoItem: false, AlternateDesc2IsStatic: false, ShowInInventoryUI: false, AlternateDescIsStatic: false, GrantingIncrementsLevel: false, CanUpgradeLevelAtMerchant: false, GrantingIncrementsRarity: false } in Morrison.<br/>
		/// </remarks>
		ILiteItemData ItemData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecipeIconId: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "" in Morrison.<br/>
		/// </remarks>
		string RecipeIconId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DescriptionLocId: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		uint DescriptionLocId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FirstSlot: 'ItemAttachSlot' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: -1 in Morrison.<br/>
		/// </remarks>
		ItemAttachSlot FirstSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
