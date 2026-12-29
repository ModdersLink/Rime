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
	/// LoadoutSlotMetaData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface ILoadoutSlotMetaData :
		IAsset
	{
		/// <summary>
		/// The type of LoadoutSlotMetaData.Slot, which differs between games.
		/// </summary>
		/// <remarks>
		/// LoadoutSlot_DBE: 'LoadoutSlot_DBE' from Madden25.<br/>
		/// LoadoutSlotEnum: 'LoadoutSlotEnum' from Madden26.<br/>
		/// </remarks>
		public union SlotUnion(LoadoutSlot_DBE, LoadoutSlotEnum);

		/// <summary>
		/// The type of LoadoutSlotMetaData.OppositeSlot, which differs between games.
		/// </summary>
		/// <remarks>
		/// LoadoutSlot_DBE: 'LoadoutSlot_DBE' from Madden25.<br/>
		/// LoadoutSlotEnum: 'LoadoutSlotEnum' from Madden26.<br/>
		/// </remarks>
		public union OppositeSlotUnion(LoadoutSlot_DBE, LoadoutSlotEnum);

		/// <summary>
		/// The type of LoadoutSlotMetaData.EquipSide, which differs between games.
		/// </summary>
		/// <remarks>
		/// LoadoutSlotEquipSide_DBE: 'LoadoutSlotEquipSide_DBE' from Madden25.<br/>
		/// LoadoutSlotEquipSideEnum: 'LoadoutSlotEquipSideEnum' from Madden26.<br/>
		/// </remarks>
		public union EquipSideUnion(LoadoutSlotEquipSide_DBE, LoadoutSlotEquipSideEnum);

		/// <remarks>
		/// AllowedItemType: 'TypeInfoRef' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { Asset: null, TypeInfo: null } in Madden25, Madden26.<br/>
		/// </remarks>
		ITypeInfoRef AllowedItemType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MarketplaceNames: 'CString[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<string> MarketplaceNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MarketplaceFilter: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "" in Madden25, Madden26.<br/>
		/// </remarks>
		string MarketplaceFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultItem: 'Asset' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IAsset? DefaultItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NonSidedDisplayName: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "" in Madden25, Madden26.<br/>
		/// </remarks>
		string NonSidedDisplayName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayName: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "" in Madden25, Madden26.<br/>
		/// </remarks>
		string DisplayName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Slot: 'LoadoutSlot_DBE' in Madden25, 'LoadoutSlotEnum' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 254 in Madden25, Madden26.<br/>
		/// </remarks>
		SlotUnion Slot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OppositeSlot: 'LoadoutSlot_DBE' in Madden25, 'LoadoutSlotEnum' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 254 in Madden25, Madden26.<br/>
		/// </remarks>
		OppositeSlotUnion OppositeSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadoutCategory: 'LoadoutCategory_DBE' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 8 in Madden25, Madden26.<br/>
		/// </remarks>
		LoadoutCategory_DBE LoadoutCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EquipSide: 'LoadoutSlotEquipSide_DBE' in Madden25, 'LoadoutSlotEquipSideEnum' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		EquipSideUnion EquipSide
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPadded: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool IsPadded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiresItemAsset: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: true in Madden26.<br/>
		/// </remarks>
		bool RequiresItemAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsMorphable: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: false in Madden26.<br/>
		/// </remarks>
		bool IsMorphable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAppearance: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: false in Madden26.<br/>
		/// </remarks>
		bool IsAppearance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
