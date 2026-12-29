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
	/// PredefinedEquipmentSlot, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IPredefinedEquipmentSlot
	{
		/// <remarks>
		/// DefaultEquipment: 'PredefinedEquipment' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { VisualUnlocks: null, Ability: null, Attachments: null } in Glacier.<br/>
		/// </remarks>
		IPredefinedEquipment DefaultEquipment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllRandomEquipment: 'EquipmentCustomizationAssetBase[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IEquipmentCustomizationAssetBase?> AllRandomEquipment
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
		/// PredefinedEquipmentList: 'PredefinedEquipmentList' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IPredefinedEquipmentList? PredefinedEquipmentList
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
