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
	/// TrapezoidDamageComponentData, declared in PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface ITrapezoidDamageComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// DamageTrapezoid: 'MirrorDamageTrapezoid' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW1, none in PVZGW2, PVZGW3.<br/>
		/// Default: { offset: { x: 0.0, y: 0.0, z: 0.0 }, Damage: 80.0, Length: 3.0, NearWidth: 2.0, FarWidth: 1.0 } in PVZGW1, { Offset: { x: 0.0, y: 0.0, z: 0.0 }, Damage: 80.0, Impulse: 50.0, RumbleHit: { LowRumble: 0.0, HighRumble: 0.0, Duration: 0.0 }, OnTriggerSelfDamage: 0.0, OnHitSelfDamageMultiplier: 0.0, TrapezoidLocation: 0, MaxYDifference: 3.0, Length: 3.0, NearWidth: 2.0, FarWidth: 1.0, GlobalUnrevivableEffect: "", UseShootTransform: false, IgnoreVictimIfOccluded: true, KillIsUnrevivable: false, HidePlayerOnUnrevivableKill: false } in PVZGW2, { Offset: { x: 0.0, y: 0.0, z: 0.0 }, RumbleHit: { LowRumble: 0.0, HighRumble: 0.0, Duration: 0.0 }, TrapezoidLocation: 0, FarWidth: 1.0, OnTriggerSelfDamage: 0.0, OnHitSelfDamageMultiplier: 0.0, MaxYDifference: 3.0, Impulse: 50.0, NearWidth: 2.0, Damage: 80.0, Length: 3.0, GlobalUnrevivableEffect: "", UseCameraTransform: false, IgnoreVictimIfOccluded: true, NotifyDamageGiverWeapon: false, OcclusionIncludesCharactersDifferentTeam: false, UseShootTransform: false, OcclusionIncludesCharactersSameTeam: false, HidePlayerOnUnrevivableKill: false, KillIsUnrevivable: false } in PVZGW3.<br/>
		/// </remarks>
		IMirrorDamageTrapezoid DamageTrapezoid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageType: 'DamageType' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 2 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IDamageType? DamageType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialPair: 'MaterialDecl' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW1, PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { Packed: 0 } in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IMaterialDecl MaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Buff: 'BuffData' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IBuffData? Buff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroupDamage: 'Boolean' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool GroupDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageMultiplier: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 1.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float DamageMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageIndicatorType: 'DamageIndicatorType' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 2 in PVZGW3.<br/>
		/// </remarks>
		DamageIndicatorType DamageIndicatorType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemoveBuffOnExitArea: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool RemoveBuffOnExitArea
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
