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
	/// PVZCharacterWeaponSwitchingComponentData, declared in PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2.<br/>
	/// </remarks>
	public interface IPVZCharacterWeaponSwitchingComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// MeleeTrapezoid: 'MirrorDamageTrapezoid' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// Default: { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Damage: 80.0, Impulse: 50.0, RumbleHit: { LowRumble: 0.0, HighRumble: 0.0, Duration: 0.0 }, OnTriggerSelfDamage: 0.0, OnHitSelfDamageMultiplier: 0.0, TrapezoidLocation: 0, MaxYDifference: 3.0, Length: 3.0, NearWidth: 2.0, FarWidth: 1.0, GlobalUnrevivableEffect: "", UseShootTransform: false, IgnoreVictimIfOccluded: true, KillIsUnrevivable: false, HidePlayerOnUnrevivableKill: false } in PVZGW2.<br/>
		/// </remarks>
		IMirrorDamageTrapezoid MeleeTrapezoid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroundToAirThreshold: 'Float32' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 2.0 in PVZGW2.<br/>
		/// </remarks>
		float GroundToAirThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AirToGroundThreshold: 'Float32' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 1.8 in PVZGW2.<br/>
		/// </remarks>
		float AirToGroundThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimaryWeaponSlot: 'WeaponSlot' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 0 in PVZGW2.<br/>
		/// </remarks>
		WeaponSlot PrimaryWeaponSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InAirWeaponSlot: 'WeaponSlot' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 11 in PVZGW2.<br/>
		/// </remarks>
		WeaponSlot InAirWeaponSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeWeaponSlot: 'WeaponSlot' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 11 in PVZGW2.<br/>
		/// </remarks>
		WeaponSlot MeleeWeaponSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomWeaponSlot: 'WeaponSlot' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 11 in PVZGW2.<br/>
		/// </remarks>
		WeaponSlot ZoomWeaponSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
