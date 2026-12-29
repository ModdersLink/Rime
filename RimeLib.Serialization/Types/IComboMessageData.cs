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
	/// ComboMessageData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IComboMessageData
	{
		/// <remarks>
		/// DamageInfo: 'MEDamageInfo' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { DamageProvider: null, ShouldForceDamage: null, IsTrueDamage: null, IgnoreShieldGate: null, IgnoreHealthGate: null, ImpulseProvider: null, DamageVsShieldScalar: null, DamageVsArmorScalar: null, DamageVsWeakPointsScalar: null, CanTargetWeakpoints: null, IsAffectedByCoverDamageMultiplier: null, ExtraModifiers: null, MEDamageType: null, Reaction: { GuidHash: 0, ReactionChance: null } } in Contact.<br/>
		/// </remarks>
		IMEDamageInfo DamageInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Primer: 'MEComboPrimer' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMEComboPrimer? Primer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetonatorItemHash: 'UInt32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		uint DetonatorItemHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
