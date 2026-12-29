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
	/// WeaponModifierPlayerAbilityAsset, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IWeaponModifierPlayerAbilityAsset :
		IBasicPlayerAbilityAsset
	{
		/// <remarks>
		/// ModifierUnlocks: 'UnlockAssetBase[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<IUnlockAssetBase?> ModifierUnlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaitForFire: 'Boolean' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: true in Walrus.<br/>
		/// </remarks>
		bool WaitForFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
