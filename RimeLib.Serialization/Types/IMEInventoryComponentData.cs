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
	/// MEInventoryComponentData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMEInventoryComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// BroadcastTags: 'MEGameplaySystemTag[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IMEGameplaySystemTag?> BroadcastTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InventorySpace: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? InventorySpace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemList: 'ItemList' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IItemList? ItemList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemCountTracker: 'ItemCountTrackerAsset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IItemCountTrackerAsset? ItemCountTracker
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasPersistentInventory: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasPersistentInventory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
