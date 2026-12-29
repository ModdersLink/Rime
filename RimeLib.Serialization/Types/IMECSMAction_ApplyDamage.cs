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
	/// MECSMAction_ApplyDamage, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMECSMAction_ApplyDamage :
		IMECSMAction_TargetedBase
	{
		/// <remarks>
		/// InstantDamage: 'MEDamageInfo' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { DamageProvider: null, ShouldForceDamage: null, IsTrueDamage: null, IgnoreShieldGate: null, IgnoreHealthGate: null, ImpulseProvider: null, DamageVsShieldScalar: null, DamageVsArmorScalar: null, DamageVsWeakPointsScalar: null, CanTargetWeakpoints: null, IsAffectedByCoverDamageMultiplier: null, ExtraModifiers: null, MEDamageType: null, Reaction: { GuidHash: 0, ReactionChance: null } } in Contact.<br/>
		/// </remarks>
		IMEDamageInfo InstantDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamagePerSecond: 'MEDamageInfo' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { DamageProvider: null, ShouldForceDamage: null, IsTrueDamage: null, IgnoreShieldGate: null, IgnoreHealthGate: null, ImpulseProvider: null, DamageVsShieldScalar: null, DamageVsArmorScalar: null, DamageVsWeakPointsScalar: null, CanTargetWeakpoints: null, IsAffectedByCoverDamageMultiplier: null, ExtraModifiers: null, MEDamageType: null, Reaction: { GuidHash: 0, ReactionChance: null } } in Contact.<br/>
		/// </remarks>
		IMEDamageInfo DamagePerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageInterval: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.5 in Contact.<br/>
		/// </remarks>
		float DamageInterval
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
