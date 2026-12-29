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
	/// BeyondHealthComponentData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// Default of CharacterHealthComponentData.MaxHealth: 1.0 in Beyond.<br/>
	/// Default of CharacterHealthComponentData.TimeForCorpse: 0.0 in Beyond.<br/>
	/// </remarks>
	public interface IBeyondHealthComponentData :
		ICharacterHealthComponentData
	{
		/// <remarks>
		/// PeelingHitInfo: 'PeelingHitInfo' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { ApplyPeeling: false, PeelingType: 0, PeelingAreaSize: { x: 0.0, y: 0.0, z: 0.0 }, PeelingIntensity: 0.0, PeeledLimbSection: 0, CurrentLimbSectionHealthRatio: 1.0, Backface: false, DamagedByPlayerActions: true } in Beyond.<br/>
		/// </remarks>
		IPeelingHitInfo PeelingHitInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CorpseData: 'BeyondCorpseData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { OnDeathDiseabledRagdollPartIDs: null, CorpseVisibilityTime: 5.0, CorpseDeletionTime: 5.0, ShouldCleanupCorpse: false } in Beyond.<br/>
		/// </remarks>
		IBeyondCorpseData CorpseData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ArmorDamageEffectSet: 'BeyondInjurySet' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBeyondInjurySet? ArmorDamageEffectSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultMedPackFailActionTags: 'ChoreographerActionTagList' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Tags: null } in Beyond.<br/>
		/// </remarks>
		IChoreographerActionTagList DefaultMedPackFailActionTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnDamagedDelegate: 'OnDamagedDelegate' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		OnDamagedDelegate OnDamagedDelegate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageBlockCondition: 'BoolProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBoolProvider? DamageBlockCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MedPackSuccessActionTags: 'ChoreographerActionTagList' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Tags: null } in Beyond.<br/>
		/// </remarks>
		IChoreographerActionTagList MedPackSuccessActionTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImmuneToThoseEntityTags: 'EntityTag[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IEntityTag> ImmuneToThoseEntityTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImmuneToAllButThoseEntityTags: 'EntityTag[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IEntityTag> ImmuneToAllButThoseEntityTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageFormulaOverride: 'DamageFormulaDelegate' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		DamageFormulaDelegate DamageFormulaOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Resistances: 'ResistanceData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Resistances: null } in Beyond.<br/>
		/// </remarks>
		IResistanceData Resistances
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutOfMedPackFailActionTags: 'ChoreographerActionTagList' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Tags: null } in Beyond.<br/>
		/// </remarks>
		IChoreographerActionTagList OutOfMedPackFailActionTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InjurySet: 'BeyondInjurySet' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBeyondInjurySet? InjurySet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MispredictedDeathTimeline: 'BWTimelineReference' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Timeline: null } in Beyond.<br/>
		/// </remarks>
		IBWTimelineReference MispredictedDeathTimeline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MedPackSetup: 'MedPackSetup' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { LargeMedPack: { MedPackDataID: { Id: 0 }, MinHealthThreshold: 0.0, MaxHealthThreshold: 1.0 }, SmallMedPack: { MedPackDataID: { Id: 0 }, MinHealthThreshold: 0.0, MaxHealthThreshold: 1.0 }, MediumMedPack: { MedPackDataID: { Id: 0 }, MinHealthThreshold: 0.0, MaxHealthThreshold: 1.0 } } in Beyond.<br/>
		/// </remarks>
		IMedPackSetup MedPackSetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthGate_MaxDamage: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		float HealthGate_MaxDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthGate_Cooldown: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		float HealthGate_Cooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeartRate: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		float HeartRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreatureDisplayStrength: 'Int32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		int CreatureDisplayStrength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultHeartRate: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 60.0 in Beyond.<br/>
		/// </remarks>
		float DefaultHeartRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultHeartbeatRegularity: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 1.0 in Beyond.<br/>
		/// </remarks>
		float DefaultHeartbeatRegularity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReviveHealthPercent: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		float ReviveHealthPercent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthGate_Duration: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		float HealthGate_Duration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsCollisionSelfDestructSpeedThreshold: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 8.0 in Beyond.<br/>
		/// </remarks>
		float PhysicsCollisionSelfDestructSpeedThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeartbeatRegularity: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		float HeartbeatRegularity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BeyondMaxHealth: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 100.0 in Beyond.<br/>
		/// </remarks>
		float BeyondMaxHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthBarType: 'SimpleHealthComponentHealthBarType' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 1 in Beyond.<br/>
		/// </remarks>
		SimpleHealthComponentHealthBarType HealthBarType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeartbeatAmplitude: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		float HeartbeatAmplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultHeartbeatAmplitude: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 1.0 in Beyond.<br/>
		/// </remarks>
		float DefaultHeartbeatAmplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreatureDisplayRank: 'Int32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		int CreatureDisplayRank
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameplayDataMaterial: 'MaterialDecl' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { Packed: 0 } in Beyond.<br/>
		/// </remarks>
		IMaterialDecl GameplayDataMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MedPackShouldBeSetup: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool MedPackShouldBeSetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientPredictedDeath: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool ClientPredictedDeath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanBeRevivedWhileAIControlled: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool CanBeRevivedWhileAIControlled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlwaysSendTelemetryDamage: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool AlwaysSendTelemetryDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayHealthBarWhenInvisible: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool DisplayHealthBarWhenInvisible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FakeImmortal: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool FakeImmortal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImmuneToDamageFromAlly: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool ImmuneToDamageFromAlly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientPredictedHealthUpdates: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool ClientPredictedHealthUpdates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnorePhysicsCollisionDamage: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool IgnorePhysicsCollisionDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldSelfDestructIgnoreBangers: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool ShouldSelfDestructIgnoreBangers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Immortal: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool Immortal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisablePhysicsOnDeath: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool DisablePhysicsOnDeath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnorePhysicsCollisionDamageAgainstPlayer: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool IgnorePhysicsCollisionDamageAgainstPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldSelfDestructIgnoreIndestructibleBangers: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool ShouldSelfDestructIgnoreIndestructibleBangers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldPhysicsCollisionSelfDestruct: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool ShouldPhysicsCollisionSelfDestruct
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
