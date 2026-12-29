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
	/// PredefinedEquipmentAndSlot, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IPredefinedEquipmentAndSlot
	{
		/// <remarks>
		/// equipment: 'PredefinedEquipment' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { VisualUnlocks: null, Ability: null, Attachments: null } in Glacier.<br/>
		/// </remarks>
		IPredefinedEquipment equipment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadoutSlot: 'LoadoutSlotAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ILoadoutSlotAsset? LoadoutSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadoutSlotId: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint LoadoutSlotId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
