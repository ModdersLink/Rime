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
	/// CustomizeWeaponLoadoutData, declared in MOHW.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW.<br/>
	/// </remarks>
	public interface ICustomizeWeaponLoadoutData :
		IAsset
	{
		/// <remarks>
		/// Weapons: 'UnlockWeaponAndSlot[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IUnlockWeaponAndSlot> Weapons
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActiveSlot: 'WeaponSlot' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		WeaponSlot ActiveSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemoveAllExistingWeapons: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool RemoveAllExistingWeapons
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
