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
	/// MESoldierHealthComponentData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of CharacterHealthComponentData.MaxHealth: 100.0 in Contact.<br/>
	/// Default of CharacterHealthComponentData.TimeForCorpse: 60.0 in Contact.<br/>
	/// </remarks>
	public interface IMESoldierHealthComponentData :
		ISoldierHealthComponentData
	{
		/// <remarks>
		/// MaxHealthStat: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? MaxHealthStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthRegenCooldown: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 5.0 in Contact.<br/>
		/// </remarks>
		float HealthRegenCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthRegenCooldownProvider: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? HealthRegenCooldownProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthRegenRate: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 2.0 in Contact.<br/>
		/// </remarks>
		float HealthRegenRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthRegenRateStat: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? HealthRegenRateStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHealthRegenPoint: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? MaxHealthRegenPoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthType: 'SoldierHealthType' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		SoldierHealthType HealthType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldCleanUpCorpse: 'BoolProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBoolProvider? ShouldCleanUpCorpse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeForCorpseProvider: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? TimeForCorpseProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAffectedByMaxCorpseCount: 'BoolProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBoolProvider? IsAffectedByMaxCorpseCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TryToCleanUpWhenOutOfSight: 'BoolProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBoolProvider? TryToCleanUpWhenOutOfSight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageResistances: 'DamageResistance[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IDamageResistance> DamageResistances
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceResistance: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? ForceResistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ArmoredDamageReductionFromWeapons: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? ArmoredDamageReductionFromWeapons
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinDamageAfterArmoredDamageReductionFromWeapons: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? MinDamageAfterArmoredDamageReductionFromWeapons
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxShields: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 100.0 in Contact.<br/>
		/// </remarks>
		float MaxShields
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxShieldsStat: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? MaxShieldsStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldRegenRate: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 10.0 in Contact.<br/>
		/// </remarks>
		float ShieldRegenRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldRegenRateStat: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? ShieldRegenRateStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldRegenCooldown: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 5.0 in Contact.<br/>
		/// </remarks>
		float ShieldRegenCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldRegenCooldownProvider: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? ShieldRegenCooldownProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConditionalImpactMaterials: 'ConditionalImpactMaterialAsset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IConditionalImpactMaterialAsset? ConditionalImpactMaterials
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConditionalImpactOffsets: 'ConditionalImpactOffsetAsset' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IConditionalImpactOffsetAsset? ConditionalImpactOffsets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionImpactPackage: 'MEImpactPackage' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMEImpactPackage? CollisionImpactPackage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthGate: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? HealthGate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthGateActivationThreshold: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? HealthGateActivationThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthGateTime: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? HealthGateTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthGateCooldown: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? HealthGateCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldGate: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? ShieldGate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldGateTime: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? ShieldGateTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldGateCooldown: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? ShieldGateCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimerResistances: 'MEPrimerResistanceMapping[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IMEPrimerResistanceMapping> PrimerResistances
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AffectedByDamageModifiers: 'MEDamageModifierTypeRef[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IMEDamageModifierTypeRef> AffectedByDamageModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageCap: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? DamageCap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegenWhenDownPercentage: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.25 in Contact.<br/>
		/// </remarks>
		float RegenWhenDownPercentage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegenWhenAlivePercentage: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1.0 in Contact.<br/>
		/// </remarks>
		float RegenWhenAlivePercentage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegenRevivePercentage: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1.0 in Contact.<br/>
		/// </remarks>
		float RegenRevivePercentage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResourcePerHealthPercent: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? ResourcePerHealthPercent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AntBinding: 'MESoldierHealthComponentBinding' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { TookDamage: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DamageYaw: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DamageRelativeYaw: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DamageForce: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Contact.<br/>
		/// </remarks>
		IMESoldierHealthComponentBinding AntBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TookDamageGSIgnoreTimer: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float TookDamageGSIgnoreTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutOfCombatSaveDelayInSeconds: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 5.0 in Contact.<br/>
		/// </remarks>
		float OutOfCombatSaveDelayInSeconds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageTakenEventMaxTime: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 30.0 in Contact.<br/>
		/// </remarks>
		float DamageTakenEventMaxTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinPercetageOfHealthOnGameLoad: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.25 in Contact.<br/>
		/// </remarks>
		float MinPercetageOfHealthOnGameLoad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Immortal: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool Immortal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FakeImmortal: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool FakeImmortal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MustFireOnKilledEvent: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool MustFireOnKilledEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
