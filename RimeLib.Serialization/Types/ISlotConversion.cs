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
	/// SlotConversion, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden25, Madden26.<br/>
	/// </remarks>
	public interface ISlotConversion
	{
		/// <summary>
		/// The type of SlotConversion.InvalidSlots, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;LoadoutSlot_DBE&gt;: 'LoadoutSlot_DBE[]' from Madden25.<br/>
		/// IList&lt;LoadoutSlotEnum&gt;: 'LoadoutSlotEnum[]' from Madden26.<br/>
		/// </remarks>
		public union InvalidSlotsUnion(IList<LoadoutSlot_DBE>, IList<LoadoutSlotEnum>);

		/// <summary>
		/// The type of SlotConversion.ValidSlots, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;LoadoutSlot_DBE&gt;: 'LoadoutSlot_DBE[]' from Madden25.<br/>
		/// IList&lt;LoadoutSlotEnum&gt;: 'LoadoutSlotEnum[]' from Madden26.<br/>
		/// </remarks>
		public union ValidSlotsUnion(IList<LoadoutSlot_DBE>, IList<LoadoutSlotEnum>);

		/// <remarks>
		/// InvalidSlots: 'LoadoutSlot_DBE[]' in Madden25, 'LoadoutSlotEnum[]' in Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		InvalidSlotsUnion InvalidSlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ValidSlots: 'LoadoutSlot_DBE[]' in Madden25, 'LoadoutSlotEnum[]' in Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		ValidSlotsUnion ValidSlots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
