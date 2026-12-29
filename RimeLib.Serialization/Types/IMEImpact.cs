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
	/// MEImpact, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IMEImpact
	{
		/// <remarks>
		/// Conditional: 'BoolProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBoolProvider? Conditional
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AreaOfEffect: 'MEImpactArea' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { DoDetailedAreaCollisionForTarget: null, ContributesToMaxTargetLimit: null, MaxTargets: null, DamageScaleAtEdge: null, AreaShape: null, DoDetailedAreaCollision: true } in Contact.<br/>
		/// </remarks>
		IMEImpactArea AreaOfEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactDirection: 'MEImpactDirection' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMEImpactDirection? ImpactDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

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
		/// StatusEffect: 'MEStatusEffect' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMEStatusEffect? StatusEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CarrierStatusEffect: 'MEStatusEffect' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMEStatusEffect? CarrierStatusEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttackerStatusEffect: 'MEStatusEffect' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMEStatusEffect? AttackerStatusEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ComboData: 'MEImpactComboData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { ComboSourceTag: null, ComboDetonationDamageModifier: null, ComboDetonationForceModifier: null, IsComboDetonator: false } in Contact.<br/>
		/// </remarks>
		IMEImpactComboData ComboData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactMaterial: 'MaterialDecl' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { Packed: 0 } in Contact.<br/>
		/// </remarks>
		IMaterialDecl ImpactMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactEffect: 'EffectBlueprint' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IEffectBlueprint? ImpactEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EffectOrientation: 'ImpactEffectOrientation' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		ImpactEffectOrientation EffectOrientation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterImpactEffectOrientation: 'ImpactEffectOrientation' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 4 in Contact.<br/>
		/// </remarks>
		ImpactEffectOrientation CharacterImpactEffectOrientation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactSound: 'SoundAsset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ISoundAsset? ImpactSound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetMask: 'MEImpactTargetMask' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { StaticGeometry: true, EnemySoldiers: true, FriendlySoldiers: false, Bangers: false, Debris: false, ExcludePrimaryTarget: false } in Contact.<br/>
		/// </remarks>
		IMEImpactTargetMask TargetMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
