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
	/// BoolProvider_PlayerHasItem, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IBoolProvider_PlayerHasItem :
		IBoolProvider
	{
		/// <remarks>
		/// StorageItem: 'StorageItemData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IStorageItemData? StorageItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemDataId: 'ItemDataId' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { Id: 0 } in Beyond.<br/>
		/// </remarks>
		IItemDataId ItemDataId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
