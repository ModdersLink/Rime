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
	/// BFAI2SystemData, declared in Havana, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, Warsaw.<br/>
	/// </remarks>
	public interface IBFAI2SystemData :
		IGameAISystem
	{
		/// <remarks>
		/// CoverConstants: 'BFCoverConstantData' in Havana, Warsaw.<br/>
		/// Flags: none in Havana, Warsaw.<br/>
		/// </remarks>
		IBFCoverConstantData? CoverConstants
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageAndPrecision: 'DamageAndPrecisionData' in Havana, Warsaw.<br/>
		/// Flags: Blittable in Havana, Warsaw.<br/>
		/// Default: { BulletDamage: 30.0, AiDamageBucketTime: 0.5, IsSquadUsingDamageBucket: true } in Havana, Warsaw.<br/>
		/// </remarks>
		IDamageAndPrecisionData DamageAndPrecision
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FiringPatternCollection: 'FiringPatternCollectionData' in Havana, Warsaw.<br/>
		/// Flags: none in Havana, Warsaw.<br/>
		/// </remarks>
		IFiringPatternCollectionData? FiringPatternCollection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Targeting: 'TargetingData' in Havana, Warsaw.<br/>
		/// Flags: none in Havana, Warsaw.<br/>
		/// Default: { ForcePlayerAsTargetRange: 6.0, ForcePlayerAsTargetAfterAttackedTime: 5.0, AimOffsetY: -0.25, SquadTargettingData: { VisibleTargetLimit: 1.0, TargetLostTimer: 10.0, TargetImportanceThresholds: null, TargetRange: 50.0, ForcedAITargetRange: 10.0 } } in Havana, { ForcePlayerAsTargetRange: 6.0, ForcePlayerAsTargetAfterAttackedTime: 5.0, AimOffsetY: -0.25, SquadTargettingData: { VisibleTargetLimit: 1.0, TargetLostTimer: 10.0, TargetImportanceThresholds: null } } in Warsaw.<br/>
		/// </remarks>
		ITargetingData? Targeting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Shooting: 'ShootingData' in Havana, Warsaw.<br/>
		/// Flags: Blittable in Havana, Warsaw.<br/>
		/// Default: { KeepFiringAtPlayerTime: 4.0, KeepFiringAtAITime: 2.0 } in Havana, Warsaw.<br/>
		/// </remarks>
		IShootingData Shooting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadEngageData: 'SquadEngageData' in Havana, Warsaw.<br/>
		/// Flags: Blittable in Havana, Warsaw.<br/>
		/// Default: { EngageTime: 7.5, FindCoverTime: 4.0, FailureCooldownTime: 2.0, CooldownTime: 4.0, SecondaryTargetRadius: 3.0, CoverFireTargetRadius: 40.0, AllowedTargetHiddenTime: 2.0, WaitingToFireTime: 1.0 } in Havana, Warsaw.<br/>
		/// </remarks>
		ISquadEngageData SquadEngageData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AreaBookingSettings: 'AreaBookingSettings' in Havana, Warsaw.<br/>
		/// Flags: Blittable in Havana, Warsaw.<br/>
		/// Default: { EnemyTeamBookingRadius: 5.0, FriendlyTeamBookingRadius: 5.0, CorpseBookingTime: 0.0 } in Havana, Warsaw.<br/>
		/// </remarks>
		IAreaBookingSettings AreaBookingSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TacticalWeaponRangeSettings: 'TacticalWeaponRangeData[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<ITacticalWeaponRangeData> TacticalWeaponRangeSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EvasionSettings: 'EvasionSettings' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { EvasionValidTimeAfterShot: 3.0, MinCoverRemanTime: 0.0, MaxCoverRemanTime: 0.0, NarrowEvasionAngle: 5.0, DodgeSettings: { MaxDodgeReactTime: 0.0, MinDodgeRemainInCrouchTime: 3.0, MaxDodgeRemainInCrouchTime: 6.0, DodgeTypeBookingValidTime: 3.0, DodgeTypeBookingBlockingCone: 10.0 }, NarrowSideStepAndFireTokenSettings: { TokenCount: 0, TokenReuseTime: 0.0, UserReuseTime: 0.0, UserRetryTime: 0.0 }, NarrowDodgeTokenSettings: { TokenCount: 0, TokenReuseTime: 0.0, UserReuseTime: 0.0, UserRetryTime: 0.0 }, NarrowTakeCoverTokenSettings: { TokenCount: 0, TokenReuseTime: 0.0, UserReuseTime: 0.0, UserRetryTime: 0.0 }, MinCoverDistanceNarrowCone: 0.0, MaxCoverDistanceNarrowCone: 10.0, WideEvasionAngle: 30.0, WideSideStepAndFireTokenSettings: { TokenCount: 0, TokenReuseTime: 0.0, UserReuseTime: 0.0, UserRetryTime: 0.0 }, WideTakeCoverTokenSettings: { TokenCount: 0, TokenReuseTime: 0.0, UserReuseTime: 0.0, UserRetryTime: 0.0 }, MinCoverDistanceWideCone: 0.0, MaxCoverDistanceWideCone: 10.0, DeathReactionDistance: 8.0, DeathReactionTime: 2.0, DeathReactionTakeCoverTokenSettings: { TokenCount: 0, TokenReuseTime: 0.0, UserReuseTime: 0.0, UserRetryTime: 0.0 }, MinCoverDistanceDeathReaction: 0.0, MaxCoverDistanceDeathReaction: 10.0, DeathReactionSideStepAndFireTokenSettings: { TokenCount: 0, TokenReuseTime: 0.0, UserReuseTime: 0.0, UserRetryTime: 0.0 }, DeathReactionGrenadeTokenSettings: { TokenCount: 0, TokenReuseTime: 0.0, UserReuseTime: 0.0, UserRetryTime: 0.0 } } in Havana.<br/>
		/// </remarks>
		IEvasionSettings EvasionSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreferredRange: 'PreferredRange' in Havana, Warsaw.<br/>
		/// Flags: none in Havana, Warsaw.<br/>
		/// </remarks>
		IPreferredRange? PreferredRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TacticLimitArray: 'TacticLimit[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<ITacticLimit> TacticLimitArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
