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
	/// VeniceSoldierWeaponUnlockAsset, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IVeniceSoldierWeaponUnlockAsset :
		ISoldierWeaponUnlockAsset
	{
		/// <remarks>
		/// KitRestriction: 'KitGatedUnlock' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IKitGatedUnlock? KitRestriction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PurchaseGate: 'UnlockCategoryAsset' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IUnlockCategoryAsset? PurchaseGate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
