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
	/// PickupItemComponentData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IPickupItemComponentData :
		IGameComponentData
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
		/// ItemData: 'BeyondGstItemData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBeyondGstItemData? ItemData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultAmount: 'UInt32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 1 in Beyond.<br/>
		/// </remarks>
		uint DefaultAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DestroyOnPickup: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool DestroyOnPickup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
