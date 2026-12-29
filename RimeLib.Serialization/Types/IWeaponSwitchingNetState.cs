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
	/// WeaponSwitchingNetState, declared in Incom, Kingston, PVZGW3, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Incom, PVZGW3, Walrus, Blittable | ValueType in Kingston.<br/>
	/// </remarks>
	public interface IWeaponSwitchingNetState
	{
		/// <remarks>
		/// CurrentWeaponId: 'Int8' in Incom, Kingston, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Kingston, PVZGW3, Walrus.<br/>
		/// Default: 0 in Incom, Kingston, PVZGW3, Walrus.<br/>
		/// </remarks>
		sbyte CurrentWeaponId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerSwitchedWeapon: 'Boolean' in Incom, Kingston, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Kingston, PVZGW3, Walrus.<br/>
		/// Default: false in Incom, Kingston, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool PlayerSwitchedWeapon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuickSwitch: 'Boolean' in Incom, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Walrus.<br/>
		/// Default: false in Incom, PVZGW3, Walrus.<br/>
		/// </remarks>
		bool QuickSwitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableSwitchOnDelayedButtonRelease: 'UInt32' in Incom, Kingston, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Kingston, PVZGW3, Walrus.<br/>
		/// Default: 0 in Incom, Kingston, PVZGW3, Walrus.<br/>
		/// </remarks>
		uint DisableSwitchOnDelayedButtonRelease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutomaticFire: 'Boolean' in Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: false in Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool AutomaticFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwitchBackToPrevMaxTimePressed: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0.0 in Incom, Walrus.<br/>
		/// </remarks>
		float SwitchBackToPrevMaxTimePressed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireAndSwitchBackToPrevAction: 'UInt32' in Incom, Kingston, PVZGW3, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Kingston, PVZGW3, Walrus.<br/>
		/// Default: 0 in Incom, Kingston, PVZGW3, Walrus.<br/>
		/// </remarks>
		uint FireAndSwitchBackToPrevAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreviousWasAutomaticSwitchback: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool PreviousWasAutomaticSwitchback
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe9952f1c: 'Int32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: -1 in Kingston.<br/>
		/// </remarks>
		int _field_0xe9952f1c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsWeaponSwitchingEnabled: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool IsWeaponSwitchingEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SwitchTriggersFire: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool SwitchTriggersFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisabledWeaponsSlotBitMask: 'UInt32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		uint DisabledWeaponsSlotBitMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
