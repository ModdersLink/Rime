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
	/// ConsumableItemData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of ItemData.ItemType: 7 in Contact.<br/>
	/// Default of ItemData.IsStackable: true in Contact.<br/>
	/// Default of ItemData.CountsOnInventorySpace: false in Contact.<br/>
	/// </remarks>
	public interface IConsumableItemData :
		IMEEquipmentItemData
	{
		/// <remarks>
		/// EntryStateRef: 'CSMStateReference' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ICSMStateReference? EntryStateRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Cooldown: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float Cooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConsumableType: 'MEConsumableType' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 7 in Contact.<br/>
		/// </remarks>
		MEConsumableType ConsumableType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
