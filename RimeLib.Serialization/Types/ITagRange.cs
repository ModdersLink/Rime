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
	/// TagRange, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface ITagRange :
		IDataContainer
	{
		/// <summary>
		/// The type of TagRange.LoadoutSlot, which differs between games.
		/// </summary>
		/// <remarks>
		/// LoadoutSlot_DBE: 'LoadoutSlot_DBE' from Madden25.<br/>
		/// LoadoutSlotEnum: 'LoadoutSlotEnum' from Madden26.<br/>
		/// </remarks>
		public union LoadoutSlotUnion(LoadoutSlot_DBE, LoadoutSlotEnum);

		/// <remarks>
		/// ItemTag: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "" in Madden25, Madden26.<br/>
		/// </remarks>
		string ItemTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemAgreement: 'ItemReference' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IItemReference? ItemAgreement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemDisagreement: 'ItemReference' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IItemReference? ItemDisagreement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadoutSlot: 'LoadoutSlot_DBE' in Madden25, 'LoadoutSlotEnum' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 254 in Madden25, Madden26.<br/>
		/// </remarks>
		LoadoutSlotUnion LoadoutSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
