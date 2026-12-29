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
	/// SoldierWeaponCustomizationModifier, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface ISoldierWeaponCustomizationModifier :
		IPlayerAbilityCustomizationModifier
	{
		/// <remarks>
		/// UnlockToCreate: 'SoldierWeaponUnlockAsset' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		ISoldierWeaponUnlockAsset? UnlockToCreate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
