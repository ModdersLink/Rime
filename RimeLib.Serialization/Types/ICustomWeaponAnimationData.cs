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
	/// CustomWeaponAnimationData, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface ICustomWeaponAnimationData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockGuids: 'Guid[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<Guid> UnlockGuids
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Logic: 'UnlockEntityLogic' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		UnlockEntityLogic Logic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomWeaponAnimationBinding: 'CustomWeaponAnimationBinding' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { CustomWeaponAnimation1p: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CustomWeaponAnimation3p: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Havana.<br/>
		/// </remarks>
		ICustomWeaponAnimationBinding CustomWeaponAnimationBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
