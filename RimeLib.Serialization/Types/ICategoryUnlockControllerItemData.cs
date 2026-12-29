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
	/// CategoryUnlockControllerItemData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// Default of ItemData.InventoryOwnershipLevel: 1 in Genesis.<br/>
	/// Default of ItemData.RequiresOwner: false in Genesis.<br/>
	/// </remarks>
	public interface ICategoryUnlockControllerItemData :
		IMarketplaceItemData,
		IItemData
	{
		/// <remarks>
		/// UnlockMask: 'UInt32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		uint UnlockMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
