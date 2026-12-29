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
	/// WSWeaponModifierUnlocksEntityData, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IWSWeaponModifierUnlocksEntityData :
		IEntityData
	{
		/// <remarks>
		/// UnlocksActive: 'Boolean' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: false in Walrus.<br/>
		/// </remarks>
		bool UnlocksActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModifierUnlocks: 'UnlockAssetBase[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<IUnlockAssetBase?> ModifierUnlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
