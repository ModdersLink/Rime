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
	/// WeaponSwitchingMapData, declared in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable | Homogeneous | ValueType in PVZGW3.<br/>
	/// </remarks>
	public interface IWeaponSwitchingMapData
	{
		/// <summary>
		/// The type of WeaponSwitchingMapData.Action, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// EntryInputAction: 'EntryInputAction' from Kingston, PVZGW3.<br/>
		/// EntryInputActionEnum: 'EntryInputActionEnum' from MOHW, NFS12, Venice.<br/>
		/// </remarks>
		public union ActionUnion(int, EntryInputAction, EntryInputActionEnum);

		/// <summary>
		/// The type of WeaponSwitchingMapData.ToWeapon, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;WeaponSwitchingEnum&gt;: 'WeaponSwitchingEnum[]' from Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IList&lt;int&gt;: 'Int32[]' from MOHW.<br/>
		/// WeaponSwitchingEnum: 'WeaponSwitchingEnum' from PVZGW3.<br/>
		/// </remarks>
		public union ToWeaponUnion(IList<WeaponSwitchingEnum>, IList<int>, WeaponSwitchingEnum);

		/// <remarks>
		/// FromWeapon: 'WeaponSwitchingEnum' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: 16 in Casablanca, Kingston, 13 in Contact, Havana, Incom, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 11 in PVZGW3.<br/>
		/// </remarks>
		WeaponSwitchingEnum FromWeapon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Action: 'Int32' in Casablanca, Contact, Havana, Incom, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark, 'EntryInputAction' in Kingston, PVZGW3, 'EntryInputActionEnum' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: -1341426433 in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, PVZGW3, Tunguska, Walrus, Warsaw, Whiteshark, 128 in NFS12, Venice.<br/>
		/// </remarks>
		ActionUnion Action
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHoldTime: 'Float32' in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Contact, Havana, Incom, Kingston, PVZGW1, PVZGW2, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float MaxHoldTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ToWeapon: 'WeaponSwitchingEnum[]' in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'Int32[]' in MOHW, 'WeaponSwitchingEnum' in PVZGW3.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		ToWeaponUnion ToWeapon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireAndSwitchBackToPrev: 'Boolean' in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, Havana, Incom, Kingston, NFS12, PVZGW1, PVZGW2, PVZGW3, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool FireAndSwitchBackToPrev
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
