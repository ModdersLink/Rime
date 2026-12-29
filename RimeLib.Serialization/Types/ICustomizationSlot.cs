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
	/// CustomizationSlot, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface ICustomizationSlot :
		ICustomizationItemBase
	{
		/// <summary>
		/// The type of CustomizationSlot.SidedSlotType, which differs between games.
		/// </summary>
		/// <remarks>
		/// LoadoutSlotSidedType_DBE: 'LoadoutSlotSidedType_DBE' from Madden25.<br/>
		/// LoadoutSlotSidedTypeEnum: 'LoadoutSlotSidedTypeEnum' from Madden26.<br/>
		/// </remarks>
		public union SidedSlotTypeUnion(LoadoutSlotSidedType_DBE, LoadoutSlotSidedTypeEnum);

		/// <summary>
		/// The type of CustomizationSlot.SlotType, which differs between games.
		/// </summary>
		/// <remarks>
		/// LoadoutSlot_DBE: 'LoadoutSlot_DBE' from Madden25.<br/>
		/// LoadoutSlotEnum: 'LoadoutSlotEnum' from Madden26.<br/>
		/// </remarks>
		public union SlotTypeUnion(LoadoutSlot_DBE, LoadoutSlotEnum);

		/// <remarks>
		/// SidedSlotType: 'LoadoutSlotSidedType_DBE' in Madden25, 'LoadoutSlotSidedTypeEnum' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		SidedSlotTypeUnion SidedSlotType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlotType: 'LoadoutSlot_DBE' in Madden25, 'LoadoutSlotEnum' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, 254 in Madden26.<br/>
		/// </remarks>
		SlotTypeUnion SlotType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceHelmetVisibility: 'Boolean' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: false in Madden25, Madden26.<br/>
		/// </remarks>
		bool ForceHelmetVisibility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultCompatibility: 'ItemCompatibility' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0 in Madden26.<br/>
		/// </remarks>
		ItemCompatibility DefaultCompatibility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowFilterWidget: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: true in Madden26.<br/>
		/// </remarks>
		bool ShowFilterWidget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UserCompatibility: 'Boolean' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: false in Madden26.<br/>
		/// </remarks>
		bool UserCompatibility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
