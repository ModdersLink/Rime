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
	/// CharacterSimpleWeaponComponentData, declared in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface ICharacterSimpleWeaponComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// WeaponOffset: 'LinearTransform' in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		ILinearTransform WeaponOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireTarget: 'LinearTransform' in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		ILinearTransform FireTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 2 in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageGiverName: 'CString' in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: "" in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		string DamageGiverName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponFiring: 'WeaponFiringData' in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IWeaponFiringData? WeaponFiring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
