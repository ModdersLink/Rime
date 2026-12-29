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
	/// BattleAISystemData, declared in Casablanca, Incom, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IBattleAISystemData :
		IGameAISystem
	{
		/// <remarks>
		/// CoverConstants: 'CoverConstantData' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		ICoverConstantData? CoverConstants
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FiringPatternCollection: 'FiringPatternCollectionData' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IFiringPatternCollectionData? FiringPatternCollection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Targeting: 'TargetingData' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		ITargetingData? Targeting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Shooting: 'ShootingData' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Tunguska, Whiteshark.<br/>
		/// Default: { KeepFiringAtTargetTime: 4.0 } in Casablanca, { KeepFiringAtPlayerTime: 4.0, KeepFiringAtAITime: 2.0 } in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IShootingData Shooting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadEngageData: 'SquadEngageData' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Tunguska, Whiteshark.<br/>
		/// Default: { EngageTime: 7.5, FindCoverTime: 4.0, FailureCooldownTime: 2.0, CooldownTime: 4.0, SecondaryTargetRadius: 3.0, CoverFireTargetRadius: 40.0, AllowedTargetHiddenTime: 2.0, WaitingToFireTime: 1.0 } in Casablanca, Tunguska, Whiteshark, { EngageTime: 7.5, FindCoverTime: 4.0, FailureCooldownTime: 2.0, CooldownTime: 4.0, SecondaryTargetRadius: 3.0, CoverFireTargetRadius: 40.0, AllowedTargetHiddenTime: 2.0, WaitingToFireTime: 1.0, EnableAIRecordSystem: false } in Incom, Walrus.<br/>
		/// </remarks>
		ISquadEngageData SquadEngageData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AreaBookingSettings: 'AreaBookingSettings' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Tunguska, Whiteshark.<br/>
		/// Default: { EnemyTeamBookingRadius: 5.0, FriendlyTeamBookingRadius: 5.0, CorpseBookingRadius: 1.0, SquadEnemyBookingRadius: 7.0, SquadFriendlyBookingRadius: 7.0, CorpseBookingTime: 0.0 } in Casablanca, { EnemyTeamBookingRadius: 5.0, FriendlyTeamBookingRadius: 5.0, CorpseBookingTime: 0.0 } in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IAreaBookingSettings AreaBookingSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadSettings: 'SquadSettings' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { SquadLeaderMoveOrderDuration: 4.0, MoveOrderAnimationMinDistance: 10.0, GruntMoveDelayMin: 0.0, GruntMoveDelayMax: 0.0 } in Casablanca.<br/>
		/// </remarks>
		ISquadSettings SquadSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlertnessData: 'AlertnessData' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Blittable | Homogeneous in Incom, Walrus, Blittable in Tunguska.<br/>
		/// Default: { AlertTransitionData: null, EnableAlertnessStates: false } in Casablanca, { EnableAlertnessStates: false, EnableAlertBySuppression: true } in Incom, Walrus, { EnableAlertnessStates: false } in Tunguska.<br/>
		/// </remarks>
		IAlertnessData AlertnessData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwarenessData: 'AwarenessData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { DegreesOfTargetLKPAngleChangeForSurprise: 70.0, TimeToSearchAreaCurve: null, TimeToCombatInvestigateCurve: null, TimeInCombatBeforeSearchingArea: 22.0, TimeInCombatBeforeCombatInvestigate: 6.0, DistanceFractionWhenNewEventIsMoreUrgent: 0.5, TimeBeforeNewEventIsMoreUrgent: 4.0, MaxDistanceForAlliedVisionSpreadingAwareness: 7.0, MaxDistanceForAlliedVisionToStationaryInvestigate: 40.0, TimeWithLOSForAlliedVisionSpreadingAwareness: 1.0, CalloutDelays: null, ElevateInvestigationsDuringSearchAreaTo: 3, UseTimeToSearchAreaCurve: false, UseTimeToCombatInvestigateCurve: false, ReturnToSearchAreaAfterInvestigating: false } in Casablanca.<br/>
		/// </remarks>
		IAwarenessData AwarenessData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoundData: 'SoundData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { SoundTemplates: null, HeadshotsSilent: false } in Casablanca.<br/>
		/// </remarks>
		ISoundData SoundData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThreatData: 'ThreatData' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { PlayerPresenceThreatRadius: 3.0, PlayerLineOfFireThreatRadius: 6.0 } in Casablanca.<br/>
		/// </remarks>
		IThreatData ThreatData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreferredRange: 'PreferredRange' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IPreferredRange? PreferredRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileData: 'ProjectileData' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Tunguska.<br/>
		/// Default: { EnableFleeFromFriendlyGrenades: false } in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IProjectileData ProjectileData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
