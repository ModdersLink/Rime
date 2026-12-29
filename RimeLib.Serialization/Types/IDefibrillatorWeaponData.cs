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
	/// DefibrillatorWeaponData, declared in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Glacier, Havana, Incom, Kingston, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IDefibrillatorWeaponData :
		IBFWeaponData,
		IWeaponData
	{
		/// <remarks>
		/// AttackTime: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, Tunguska, Venice, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.25 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float AttackTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FullHealthTime: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 2.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float FullHealthTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialStartHealth: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.5 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float InitialStartHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAngleToVictimXZ: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 32.0 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float MaxAngleToVictimXZ
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefibActionCooldownTime: 'Float32' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.75 in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float DefibActionCooldownTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageMinimumValue: 'Float32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 20.0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		float DamageMinimumValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageMaximumValue: 'Float32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 100.0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		float DamageMaximumValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReviveType: 'ReviveType' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 3 in Casablanca, Kingston.<br/>
		/// </remarks>
		ReviveType ReviveType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpgradeWeaponData: 'DefibrillatorUpgradeWeaponData' in Casablanca, Contact, Glacier, Havana, Incom, Kingston, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark, Blittable in Glacier, Kingston.<br/>
		/// Default: { UpgradeUnlock: null, AttackTime: 0.25, FullHealthTime: 2.0, InitialStartHealth: 0.5, DefibActionCooldownTime: 0.75 } in Casablanca, Contact, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark, { InitialStartHealth: 0.5, DefibActionCooldownTime: 0.75, AttackTime: 0.25, FullHealthTime: 2.0 } in Glacier, { DefibActionCooldownTime: 0.75, AttackTime: 0.25, FullHealthTime: 2.0, InitialStartHealth: 0.5 } in Kingston.<br/>
		/// </remarks>
		IDefibrillatorUpgradeWeaponData UpgradeWeaponData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxClientBodyDistance: 'Float32' in Contact, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 5.0 in Contact, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float MaxClientBodyDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientSideRevive: 'Boolean' in Contact, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Contact, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool ClientSideRevive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReviveTime: 'Float32' in NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: 3.0 in NFS12, Venice.<br/>
		/// </remarks>
		float ReviveTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientSideKillInVehicles: 'Boolean' in Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska, Warsaw.<br/>
		/// Default: true in Tunguska, Warsaw.<br/>
		/// </remarks>
		bool ClientSideKillInVehicles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
