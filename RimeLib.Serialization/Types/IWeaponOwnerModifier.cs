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
	/// WeaponOwnerModifier, declared in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IWeaponOwnerModifier :
		IWeaponModifierDynamicBase
	{
		/// <summary>
		/// The type of WeaponOwnerModifier.Unlock, which differs between games.
		/// </summary>
		/// <remarks>
		/// IWeaponUnlockAsset?: 'WeaponUnlockAsset' from Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// IUnlockAsset?: 'UnlockAsset' from Glacier, Kingston.<br/>
		/// </remarks>
		public union UnlockUnion(IWeaponUnlockAsset?, IUnlockAsset?);

		/// <remarks>
		/// Unlock: 'WeaponUnlockAsset' in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark, 'UnlockAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		UnlockUnion Unlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponOwnerModifierAggregateReference: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt WeaponOwnerModifierAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
