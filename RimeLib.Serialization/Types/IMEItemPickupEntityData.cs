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
	/// MEItemPickupEntityData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMEItemPickupEntityData :
		IMEItemActionEntityData
	{
		/// <remarks>
		/// ItemList: 'ItemQuantityInfo[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IItemQuantityInfo> ItemList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Loot: 'LootDropObject' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ILootDropObject? Loot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NotificationText: 'LocalizedStringReference' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { StringId: 0 } in Contact.<br/>
		/// </remarks>
		ILocalizedStringReference NotificationText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoFireNotification: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool AutoFireNotification
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
