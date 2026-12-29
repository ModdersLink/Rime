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
	/// GetItemCountInPlayerStorageEntityData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IGetItemCountInPlayerStorageEntityData :
		IEntityData
	{
		/// <remarks>
		/// StorageItems: 'StorageItemData[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IStorageItemData?> StorageItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemToCheck: 'GstItemData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IGstItemData? ItemToCheck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemDataIdToCheck: 'UInt32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		uint ItemDataIdToCheck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 2 in Beyond.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateCountOnInit: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool UpdateCountOnInit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ListenForItemChangeMessages: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool ListenForItemChangeMessages
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
