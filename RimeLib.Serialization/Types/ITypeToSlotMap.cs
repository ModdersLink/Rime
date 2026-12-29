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
	/// TypeToSlotMap, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden25, Madden26.<br/>
	/// </remarks>
	public interface ITypeToSlotMap
	{
		/// <summary>
		/// The type of TypeToSlotMap.SlotType, which differs between games.
		/// </summary>
		/// <remarks>
		/// LoadoutSlot_DBE: 'LoadoutSlot_DBE' from Madden25.<br/>
		/// LoadoutSlotEnum: 'LoadoutSlotEnum' from Madden26.<br/>
		/// </remarks>
		public union SlotTypeUnion(LoadoutSlot_DBE, LoadoutSlotEnum);

		/// <remarks>
		/// AssetType: 'TypeInfoRef' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { Asset: null, TypeInfo: null } in Madden25, Madden26.<br/>
		/// </remarks>
		ITypeInfoRef AssetType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlotType: 'LoadoutSlot_DBE' in Madden25, 'LoadoutSlotEnum' in Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		SlotTypeUnion SlotType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
