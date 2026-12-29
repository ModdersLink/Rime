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
	/// BeyondDamageData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IBeyondDamageData :
		IBeyondDamageInfoBase
	{
		/// <remarks>
		/// PeelingHitData: 'PeelingHitData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { PeelingAreaSizeProvider: null, CurrentLimbSectionHealthRatio: 1.0, PeeledLimbSection: 0, PeelingAreaSizeMin: 0.01, PeelingType: 0, PeelingIntensity: 1.0, ApplyPeeling: true, Backface: false } in Beyond.<br/>
		/// </remarks>
		IPeelingHitData PeelingHitData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Damage: 'StatFloat' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Provider: null, Formula: null, DefaultValue: 1.0 } in Beyond.<br/>
		/// </remarks>
		IStatFloat Damage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeakpointMultiplier: 'StatFloat' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Provider: null, Formula: null, DefaultValue: 1.0 } in Beyond.<br/>
		/// </remarks>
		IStatFloat WeakpointMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitReactPushDistance: 'StatFloat' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Provider: null, Formula: null, DefaultValue: 0.0 } in Beyond.<br/>
		/// </remarks>
		IStatFloat HitReactPushDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Penetration: 'StatFloat' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Provider: null, Formula: null, DefaultValue: 0.0 } in Beyond.<br/>
		/// </remarks>
		IStatFloat Penetration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResistanceNegation: 'StatFloat' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Provider: null, Formula: null, DefaultValue: 0.0 } in Beyond.<br/>
		/// </remarks>
		IStatFloat ResistanceNegation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceOfImpact: 'StatFloat' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Provider: null, Formula: null, DefaultValue: 0.0 } in Beyond.<br/>
		/// </remarks>
		IStatFloat ForceOfImpact
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CriticalHitSettings: 'CriticalHitData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { AllowCriticalHit: false, CriticalHitCondition: null, CriticalHitDefaultMultiplier: 0.0, CriticalHitMultiplierProvider: null } in Beyond.<br/>
		/// </remarks>
		ICriticalHitData CriticalHitSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnApplyHitReactDamage: 'StatFloat' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Provider: null, Formula: null, DefaultValue: 0.0 } in Beyond.<br/>
		/// </remarks>
		IStatFloat OnApplyHitReactDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatusEffectOnDamage: 'BWStatusEffect' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBWStatusEffect? StatusEffectOnDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReactionDescriptionFlags: 'UInt64' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		ulong ReactionDescriptionFlags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageTypeProvider: 'IntegerProvider_DamageTypeBase' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IIntegerProvider_DamageTypeBase? DamageTypeProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReactionDescriptionFlagProvider: 'IntegerProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IIntegerProvider? ReactionDescriptionFlagProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageDescriptionFlags: 'UInt64' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		ulong DamageDescriptionFlags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageType: 'DamageTypeRef' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { DamageTypeId: 0 } in Beyond.<br/>
		/// </remarks>
		IDamageTypeRef DamageType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldApplyDamage: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool ShouldApplyDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiresGear: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool RequiresGear
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyForceOnNoDamage: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool ApplyForceOnNoDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
