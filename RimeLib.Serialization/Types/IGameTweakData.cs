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
	/// GameTweakData, declared in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IGameTweakData :
		IGameAIDifficultyData
	{
		/// <summary>
		/// The type of GameTweakData.AISoundDefaults, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBFAISoundDefaults: 'BFAISoundDefaults' from Havana.<br/>
		/// IAISoundDefaults?: 'AISoundDefaults' from Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		public union AISoundDefaultsUnion(IBFAISoundDefaults, IAISoundDefaults?);

		/// <remarks>
		/// Common: 'GameTweakCommon' in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus, Blittable in Havana, Warsaw, Whiteshark.<br/>
		/// Default: { SensingConeRange: 40.0, SensingConeRangeFarModifier: 1.1, SensingConeFarTime: 10.0, SensingConeRangeWhenAlerted: 60.0, SensingConeAngle: 60.0, SensingConeAngleWhenAlerted: 60.0, SensingPeripheralConeRange: 25.0, SensingPeripheralConeAngle: 55.0, SensingConeRangeNightTime: 25.0, SensingPeripheralConeRangeNightTime: 25.0, SensingConeAngleNightTime: 55.0, SensingPeripheralConeAngleNightTime: 55.0, SensingConeRangeInvestigate: 25.0, SensingPeripheralConeRangeInvestigate: 25.0, SensingConeAngleInvestigate: 55.0, SensingPeripheralConeAngleInvestigate: 55.0, SensingConeRangeInvestigateNightTime: 25.0, SensingPeripheralConeRangeInvestigateNightTime: 25.0, SensingConeAngleInvestigateNightTime: 55.0, SensingPeripheralConeAngleInvestigateNightTime: 55.0, SensingConeRangeSearch: 25.0, SensingPeripheralConeRangeSearch: 25.0, SensingConeAngleSearch: 55.0, SensingPeripheralConeAngleSearch: 55.0, SensingHumanCrouchPoseVisionModifier: 1.0, SensingHumanPronePoseVisionModifier: 1.0, SensingConeAngleAbove: 15.0, SensingConeAngleBelow: 55.0, SensingShotFiredDistance: 120.0, SensingHumanDrivenVehicleDistance: 50.0, SensingExplosionDistance: 120.0, SensingGrenadeDistance: 12.0, SensingGasGrenadeDistance: 50.0, SensingCloseSensingDistance: 2.5, SensingAllowedHeightDifferenceWhenInCloseSensing: 1.75, CombatGroupAlertTime: 2.0, CombatGroupAlertNoLOSTimeOut: 30.0, FriendliesAlertNoLOSTimeOut: 6.0, DistanceToAwareTimeCurveCentral: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, DistanceToAwareTimeCurvePeripheral: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, DistanceToAwareTimeInSearchCurveCentral: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, DistanceToAwareTimeInSearchCurvePeripheral: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, DistanceToAlertTimeCurveCloseProximity: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, CloseProximityDistance: 3.0, AwareInFreezePenaltyMultiplier: 0.3, AwareStandingPenaltyMultiplier: 1.0, AwareSprintingPenaltyMultiplier: 0.1, AwareCloseProximityPenaltyMultiplier: 0.5, AwareToAlertTime: 0.1, AwareTimeSpan: 15.0, AlertTimeSpan: 25.0, SuspicionBeginVisionInvestigate: 25.0, SuspicionUnawareToAware: 50.0, SuspicionAwareToAlert: 100.0, DistanceToSuspicionRateCurveCentral: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, DistanceToSuspicionRateCurvePeripheral: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, SuspicionDecayRate: 10.0, HighIntensityRadius: 10.0, ConcealmentCoolDownTime: 6.0, ConcealmentDisableAtDistance: 2.0, PassiveTime: 10.0, GrenadeMinimumTime: 10.0, GrenadeMaximumTime: 20.0, ChargeGrenadeMinimumTime: 10.0, ChargeGrenadeMaximumTime: 20.0, SimultaneousChargeCount: 4, SimultaneousVehicleUsage: 2, MinVehicleBookingDelayOnTokenAvailable: 2.0, MaxVehicleBookingDelayOnTokenAvailable: 8.0, EnemyMinTimeInMediumIntensity: 10.0, InvestigateSpamTimeLimit: 60.0, InvestigateSpamCountLimit: 3, SearchSpamTimeLimit: 60.0, SearchSpamCountLimit: 2, SearchGunShotSoundDistanceLimit: 10.0, SearchDuration: 65.0, SquadItemSupportMinTime: 120.0, SquadItemSupportMaxTime: 120.0, SquadItemSupportHumanCriticalHealthRatio: 0.5, SquadItemSupportHumanDeathCooldownModifierCount: 3, SquadItemSupportHumanDeathCooldownModifier: 0.5 } in Havana, { Passivity: { PassiveDamageTime: { Points: null, InterpolateCurve: true }, PassiveMovementTime: { Points: null, InterpolateCurve: true }, PassiveMovementDist: 1.5 }, Temperature: { AwareModifier: null, SearchThreshold: 0.5, AlertThreshold: 1.0, CooldownTimer: 5.0, CooldownPerSecond: 0.05, BroadcastReactCooldown: 60.0, UseTemperatureSettings: false, VisualTemperature: 10 }, SensingAreas: null, SensingAreasAlertedModifier: { Settings: null }, GrenadeTokens: null, TeamsWithAwareness: null, Investigate: { InvestigateCustomization: { Idle: { Settings: { KnowledgeShare: { MaxShareDistance: 15.0, Enabled: false }, EndConditions: { EndOnAreaCleared: { TimeSinceAreaCleared: 1.0, Enable: false } }, MaxInvestigators: 1, MinDistIfObstruscted: 0.25, CanStandInPlaceAndLook: false, CanGetCloserIfObstructed: false }, MinTimeBeforeReinvestigatingSamePosition: 3.0, Enabled: false }, Combat: { Settings: { KnowledgeShare: { MaxShareDistance: 15.0, Enabled: false }, EndConditions: { EndOnAreaCleared: { TimeSinceAreaCleared: 1.0, Enable: false } }, MaxInvestigators: 1, MinDistIfObstruscted: 0.25, CanStandInPlaceAndLook: false, CanGetCloserIfObstructed: false }, MinTimeBeforeReinvestigatingSamePosition: 3.0, Enabled: false }, CombatSearchArea: { Settings: { KnowledgeShare: { MaxShareDistance: 15.0, Enabled: false }, EndConditions: { EndOnAreaCleared: { TimeSinceAreaCleared: 1.0, Enable: false } }, MaxInvestigators: 1, MinDistIfObstruscted: 0.25, CanStandInPlaceAndLook: false, CanGetCloserIfObstructed: false }, MinTimeBeforeReinvestigatingSamePosition: 3.0, Enabled: false }, SearchArea: { Settings: { KnowledgeShare: { MaxShareDistance: 15.0, Enabled: false }, EndConditions: { EndOnAreaCleared: { TimeSinceAreaCleared: 1.0, Enable: false } }, MaxInvestigators: 1, MinDistIfObstruscted: 0.25, CanStandInPlaceAndLook: false, CanGetCloserIfObstructed: false }, MinTimeBeforeReinvestigatingSamePosition: 3.0, Enabled: false }, MultipleInvestigatorsSettings: { MaxDistanceFromInvestigatePoint: 2.0, MaxAttempts: 4, DistTolerance: 0.25 }, Enabled: false }, MaxTimeSinceEnemyLostToStartCombatInvestigate: 0.0, MaxTimeSinceEnemyLostToSearch: 10.0, MinTimeToStayAlertWhenAlertedBySomethingOtherThanSighting: -1.0, FallbackToSearchAreaWhenNeverSeenEnemyTime: 0.0, MinTimeFromRecentThreatToSearchArea: 0.0, CombatInvestigateCanExceedMaxSearchTime: true, AreaSearchWithoutCombatInvestigate: false, InvestigateLatestSound: true, UseInvestigationPriorities: false }, MeleeCharge: { MeleeSlotCount: 5, MeleeSlotRadius: 0.75, MeleeSlotExtrapolateDistance: 1.5, MeleeChargeTokenMinimumTime: 15.0, MeleeChargeTokenMaximumTime: 60.0, MeleeChargeTokenCount: 1, MeleeChargeMinimumCooldownTimer: 3.0, SimultaneousChargeCount: 4 }, CreatureMeleeCharge: { MeleeSlotCount: 5, MeleeSlotRadius: 0.75, MeleeSlotExtrapolateDistance: 1.5, MeleeChargeTokenMinimumTime: 15.0, MeleeChargeTokenMaximumTime: 60.0, MeleeChargeTokenCount: 1, MeleeChargeMinimumCooldownTimer: 3.0, SimultaneousChargeCount: 4 }, TargetCoordination: { FovInDegrees: 90.0, MaxDistance: 2000.0, OutOfFovFactor: 10.0, CrossFireRadius: 5.0, VisibleTimeLimit: 5.0, MinTimeInRoleAttack: 0.0, CheckCrossFire: true }, DistanceToAwareTimeCurveCentral: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, DistanceToAwareTimeCurvePeripheral: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, Corpse: { CorpseAlertDistance: 25.0, InstantlyAlertedByCorpse: false, AllowMultipleCorpseInvestigators: false, CorpsesCauseAlertnessIncrease: false, CorpsesTriggerSearchArea: true }, SensingConeRange: 40.0, SensingConeRangeWhenAlerted: 60.0, SensingConeAngle: 60.0, SensingConeAngleWhenAlerted: 60.0, SensingConeAngleAbove: 15.0, SensingConeAngleBelow: 55.0, SensingShotFiredDistance: 120.0, SensingHumanDrivenVehicleDistance: 50.0, SensingExplosionDistance: 120.0, SensingGrenadeDistance: 12.0, SensingStaticTargetObjectDistance: 30.0, SensingMovingTargetObjectDistance: 30.0, AwareCurveCentralAngle: 30.0, AwareStandingPenaltyMultiplier: 1.0, AwareToAlertTime: 0.1, VisibilityAcummulationTime: 0.33333334, HighIntensityRadius: 10.0, InvestigateSeenEnemyAlertPercent: 0.5, ConcealmentCoolDownTime: 6.0, ConcealmentDisableAtDistance: 2.0, SimultaneousVehicleUsage: 2, MinVehicleBookingDelayOnTokenAvailable: 2.0, MaxVehicleBookingDelayOnTokenAvailable: 8.0, MinVehicleEntryAvailableDelayAfterDeath: 0.0, MaxVehicleEntryAvailableDelayAfterDeath: 0.0, EnemyMinTimeInMediumIntensity: 10.0, MaxLastKnownPositionShareDistance: 50.0, BeingChargedDetectDistance: 20.0, BeingChargedAngleLimit: 20.0, MaxLastSeenDistanceForLKPLost: 8.0, MinReactionTimeForLKPReaqcuire: 0.9, MaxReactionTimeForLKPReaqcuire: 1.1, UseNewSensingAreas: false, EnableVisibilityAcummulation: false, IgnoreSoundWhenAlerted: false, IncludeTerrainInVisionTests: false, UseCoverApproxFirePositionForVision: false, EnableLastKnownPositionSharing: false, AlertedByFriendlyCombatActions: true, BeingChargedCausesAlert: false } in Incom, { SensingAreas: null, SensingAreasAlertedModifier: { Settings: null }, SensingConeRange: 40.0, SensingConeRangeAgainstVehicles: 100.0, SensingConeRangeWhenAlerted: 60.0, SensingConeAngle: 60.0, SensingConeAngleWhenAlerted: 60.0, SensingConeAngleAbove: 15.0, SensingConeAngleBelow: 55.0, SensingShotFiredDistance: 120.0, SensingHumanDrivenVehicleDistance: 50.0, SensingExplosionDistance: 120.0, SensingGrenadeDistance: 12.0, SensingStaticTargetObjectDistance: 30.0, SensingMovingTargetObjectDistance: 30.0, DistanceToAwareTimeCurveCentral: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, AwareCurveCentralAngle: 30.0, PeripheralConeRangeWhenIdle: -1.0, DistanceToAwareTimeCurvePeripheral: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, AwareStandingPenaltyMultiplier: 1.0, AwareToAlertTime: 0.1, CorpseAlertDistance: 3.0, VisibilityAcummulationTime: 0.33333334, HighIntensityRadius: 10.0, InvestigateSeenEnemyAlertPercent: 0.5, ConcealmentCoolDownTime: 6.0, ConcealmentDisableAtDistance: 2.0, PassiveTime: 10.0, GrenadeTokens: null, MeleeChargeTokenMinimumTime: 15.0, MeleeChargeTokenMaximumTime: 60.0, MeleeChargeTokenCount: 1, MeleeChargeMinimumCooldownTimer: 3.0, SimultaneousChargeCount: 4, SimultaneousVehicleUsage: 2, MinVehicleBookingDelayOnTokenAvailable: 2.0, MaxVehicleBookingDelayOnTokenAvailable: 8.0, EnemyMinTimeInMediumIntensity: 10.0, MaxTimeSinceEnemyLostToStartCombatInvestigate: 10.0, MaxTimeSinceEnemyLostToSearch: 30.0, MinTimeToStayAlertWhenAlertedBySomethingOtherThanSighting: 5.0, FallbackToSearchAreaWhenNeverSeenEnemyTime: 0.0, MinTimeFromRecentThreatToSearchArea: 0.0, InvestigateCustomization: { Idle: { MinTimeBeforeReinvestigatingSamePosition: 3.0, Settings: { MaxInvestigators: 1, MinDistIfObstruscted: 0.25, KnowledgeShare: { MaxShareDistance: 15.0, Enabled: false }, EndConditions: { EndOnAreaCleared: { TimeSinceAreaCleared: 1.0, Enable: false } }, CanStandInPlaceAndLook: false, CanGetCloserIfObstructed: false }, Enabled: false }, Combat: { MinTimeBeforeReinvestigatingSamePosition: 3.0, Settings: { MaxInvestigators: 1, MinDistIfObstruscted: 0.25, KnowledgeShare: { MaxShareDistance: 15.0, Enabled: false }, EndConditions: { EndOnAreaCleared: { TimeSinceAreaCleared: 1.0, Enable: false } }, CanStandInPlaceAndLook: false, CanGetCloserIfObstructed: false }, Enabled: false }, CombatSearchArea: { MinTimeBeforeReinvestigatingSamePosition: 3.0, Settings: { MaxInvestigators: 1, MinDistIfObstruscted: 0.25, KnowledgeShare: { MaxShareDistance: 15.0, Enabled: false }, EndConditions: { EndOnAreaCleared: { TimeSinceAreaCleared: 1.0, Enable: false } }, CanStandInPlaceAndLook: false, CanGetCloserIfObstructed: false }, Enabled: false }, SearchArea: { MinTimeBeforeReinvestigatingSamePosition: 3.0, Settings: { MaxInvestigators: 1, MinDistIfObstruscted: 0.25, KnowledgeShare: { MaxShareDistance: 15.0, Enabled: false }, EndConditions: { EndOnAreaCleared: { TimeSinceAreaCleared: 1.0, Enable: false } }, CanStandInPlaceAndLook: false, CanGetCloserIfObstructed: false }, Enabled: false }, Enabled: false }, TeamsWithAwareness: null, MaxLastKnownPositionShareDistance: 50.0, CentralAngle: 60.0, CentralViewDistance: 10.0, PeripheralAngle: 45.0, PeripheralViewDistance: 4.0, BeingChargedDetectDistance: 20.0, BeingChargedAngleLimit: 20.0, UseNewSensingAreas: false, InstantlyAlertedByCorpse: true, AllowMultipleCorpseInvestigators: false, EnableVisibilityAcummulation: false, IgnoreSoundWhenAlerted: false, CombatInvestigateCanExceedMaxSearchTime: true, AreaSearchWithoutCombatInvestigate: false, InvestigateLatestSound: false, IncludeTerrainInVisionTests: false, EnableLastKnownPositionSharing: false, CorpsesCauseAlertnessIncrease: true, CorpsesTriggerSearchArea: false, AlertedByFriendlyCombatActions: true, UseInvestigationPriorities: false, BeingShotAtTriggerSearchArea: false, BeingChargedCausesAlert: true } in Tunguska, { Passivity: { PassiveDamageTime: { Points: null, InterpolateCurve: true }, PassiveMovementTime: { Points: null, InterpolateCurve: true }, PassiveMovementDist: 1.5 }, Temperature: { AwareModifier: null, SearchThreshold: 0.5, AlertThreshold: 1.0, CooldownTimer: 5.0, CooldownPerSecond: 0.05, BroadcastReactCooldown: 60.0, UseTemperatureSettings: false, VisualTemperature: 10 }, SensingAreas: null, SensingAreasAlertedModifier: { Settings: null }, GrenadeTokens: null, TeamsWithAwareness: null, Investigate: { InvestigateCustomization: { Idle: { Settings: { KnowledgeShare: { MaxShareDistance: 15.0, Enabled: false }, EndConditions: { EndOnAreaCleared: { TimeSinceAreaCleared: 1.0, Enable: false } }, MaxInvestigators: 1, MinDistIfObstruscted: 0.25, CanStandInPlaceAndLook: false, CanGetCloserIfObstructed: false }, MinTimeBeforeReinvestigatingSamePosition: 3.0, Enabled: false }, Combat: { Settings: { KnowledgeShare: { MaxShareDistance: 15.0, Enabled: false }, EndConditions: { EndOnAreaCleared: { TimeSinceAreaCleared: 1.0, Enable: false } }, MaxInvestigators: 1, MinDistIfObstruscted: 0.25, CanStandInPlaceAndLook: false, CanGetCloserIfObstructed: false }, MinTimeBeforeReinvestigatingSamePosition: 3.0, Enabled: false }, CombatSearchArea: { Settings: { KnowledgeShare: { MaxShareDistance: 15.0, Enabled: false }, EndConditions: { EndOnAreaCleared: { TimeSinceAreaCleared: 1.0, Enable: false } }, MaxInvestigators: 1, MinDistIfObstruscted: 0.25, CanStandInPlaceAndLook: false, CanGetCloserIfObstructed: false }, MinTimeBeforeReinvestigatingSamePosition: 3.0, Enabled: false }, SearchArea: { Settings: { KnowledgeShare: { MaxShareDistance: 15.0, Enabled: false }, EndConditions: { EndOnAreaCleared: { TimeSinceAreaCleared: 1.0, Enable: false } }, MaxInvestigators: 1, MinDistIfObstruscted: 0.25, CanStandInPlaceAndLook: false, CanGetCloserIfObstructed: false }, MinTimeBeforeReinvestigatingSamePosition: 3.0, Enabled: false }, MultipleInvestigatorsSettings: { MaxDistanceFromInvestigatePoint: 2.0, MaxAttempts: 4, DistTolerance: 0.25 }, Enabled: false }, MaxTimeSinceEnemyLostToStartCombatInvestigate: 0.0, MaxTimeSinceEnemyLostToSearch: 10.0, MinTimeToStayAlertWhenAlertedBySomethingOtherThanSighting: -1.0, FallbackToSearchAreaWhenNeverSeenEnemyTime: 0.0, MinTimeFromRecentThreatToSearchArea: 0.0, CombatInvestigateCanExceedMaxSearchTime: true, AreaSearchWithoutCombatInvestigate: false, InvestigateLatestSound: true, UseInvestigationPriorities: false }, MeleeCharge: { MeleeSlotCount: 5, MeleeSlotRadius: 0.75, MeleeSlotExtrapolateDistance: 1.5, MeleeChargeTokenMinimumTime: 15.0, MeleeChargeTokenMaximumTime: 60.0, MeleeChargeTokenCount: 1, MeleeChargeMinimumCooldownTimer: 3.0, SimultaneousChargeCount: 4 }, CreatureMeleeCharge: { MeleeSlotCount: 5, MeleeSlotRadius: 0.75, MeleeSlotExtrapolateDistance: 1.5, MeleeChargeTokenMinimumTime: 15.0, MeleeChargeTokenMaximumTime: 60.0, MeleeChargeTokenCount: 1, MeleeChargeMinimumCooldownTimer: 3.0, SimultaneousChargeCount: 4 }, TargetCoordination: { FovInDegrees: 90.0, MaxDistance: 2000.0, OutOfFovFactor: 10.0, CrossFireRadius: 5.0, VisibleTimeLimit: 5.0, MinTimeInRoleAttack: 0.0, CheckCrossFire: true }, DistanceToAwareTimeCurveCentral: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, DistanceToAwareTimeCurvePeripheral: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, Corpse: { CorpseAlertDistance: 25.0, InstantlyAlertedByCorpse: false, AllowMultipleCorpseInvestigators: false, CorpsesCauseAlertnessIncrease: false, CorpsesTriggerSearchArea: true }, SensingConeRange: 40.0, SensingConeRangeWhenAlerted: 60.0, SensingConeAngle: 60.0, SensingConeAngleWhenAlerted: 60.0, SensingConeAngleAbove: 15.0, SensingConeAngleBelow: 55.0, SensingShotFiredDistance: 120.0, SensingHumanDrivenVehicleDistance: 50.0, SensingExplosionDistance: 120.0, SensingGrenadeDistance: 12.0, SensingStaticTargetObjectDistance: 30.0, SensingMovingTargetObjectDistance: 30.0, AwareCurveCentralAngle: 30.0, AwareStandingPenaltyMultiplier: 1.0, AwareToAlertTime: 0.1, VisibilityAcummulationTime: 0.33333334, HighIntensityRadius: 10.0, InvestigateSeenEnemyAlertPercent: 0.5, ConcealmentCoolDownTime: 6.0, ConcealmentDisableAtDistance: 2.0, SimultaneousVehicleUsage: 2, MinVehicleBookingDelayOnTokenAvailable: 2.0, MaxVehicleBookingDelayOnTokenAvailable: 8.0, MinVehicleEntryAvailableDelayAfterDeath: 0.0, MaxVehicleEntryAvailableDelayAfterDeath: 0.0, EnemyMinTimeInMediumIntensity: 10.0, MaxLastKnownPositionShareDistance: 50.0, BeingChargedDetectDistance: 20.0, BeingChargedAngleLimit: 20.0, MaxLastSeenDistanceForLKPLost: 8.0, MinReactionTimeForLKPReaqcuire: 0.9, MaxReactionTimeForLKPReaqcuire: 1.1, UseNewSensingAreas: false, EnableVisibilityAcummulation: false, IgnoreSoundWhenAlerted: false, IncludeTerrainInVisionTests: false, UseCoverApproxFirePositionForVision: false, EnableLastKnownPositionSharing: false, AlertedByFriendlyCombatActions: true, BeingChargedCausesAlert: false, UseVisibleLKPSharing: true, UseSoundLKPUpdate: true, AimAtLKPWhenTargetLost: true } in Walrus, { SensingConeRange: 40.0, SensingConeRangeWhenAlerted: 60.0, SensingConeAngle: 60.0, SensingConeAngleWhenAlerted: 60.0, SensingConeAngleAbove: 15.0, SensingConeAngleBelow: 55.0, SensingShotFiredDistance: 120.0, SensingHumanDrivenVehicleDistance: 50.0, SensingExplosionDistance: 120.0, SensingGrenadeDistance: 12.0, DistanceToAwareTimeCurveCentral: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, AwareCurveCentralAngle: 30.0, DistanceToAwareTimeCurvePeripheral: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, AwareStandingPenaltyMultiplier: 1.0, AwareToAlertTime: 0.1, HighIntensityRadius: 10.0, ConcealmentCoolDownTime: 6.0, ConcealmentDisableAtDistance: 2.0, PassiveTime: 10.0, GrenadeMinimumTime: 10.0, GrenadeMaximumTime: 20.0, ChargeGrenadeMinimumTime: 10.0, ChargeGrenadeMaximumTime: 20.0, SimultaneousChargeCount: 4, SimultaneousVehicleUsage: 2, MinVehicleBookingDelayOnTokenAvailable: 2.0, MaxVehicleBookingDelayOnTokenAvailable: 8.0, EnemyMinTimeInMediumIntensity: 10.0 } in Warsaw, { SensingConeRange: 40.0, SensingConeRangeWhenAlerted: 60.0, SensingConeAngle: 60.0, SensingConeAngleWhenAlerted: 60.0, SensingConeAngleAbove: 15.0, SensingConeAngleBelow: 55.0, SensingShotFiredDistance: 120.0, SensingHumanDrivenVehicleDistance: 50.0, SensingExplosionDistance: 120.0, SensingGrenadeDistance: 12.0, SensingStaticTargetObjectDistance: 30.0, SensingMovingTargetObjectDistance: 30.0, DistanceToAwareTimeCurveCentral: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, AwareCurveCentralAngle: 30.0, DistanceToAwareTimeCurvePeripheral: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, AwareStandingPenaltyMultiplier: 1.0, AwareToAlertTime: 0.1, HighIntensityRadius: 10.0, ConcealmentCoolDownTime: 6.0, ConcealmentDisableAtDistance: 2.0, PassiveTime: 10.0, GrenadeMinimumTime: 10.0, GrenadeMaximumTime: 20.0, SmokeGrenadeMinimumTime: 10.0, SmokeGrenadeMaximumTime: 20.0, ChargeGrenadeMinimumTime: 10.0, ChargeGrenadeMaximumTime: 20.0, SimultaneousChargeCount: 4, SimultaneousVehicleUsage: 2, MinVehicleBookingDelayOnTokenAvailable: 2.0, MaxVehicleBookingDelayOnTokenAvailable: 8.0, EnemyMinTimeInMediumIntensity: 10.0 } in Whiteshark.<br/>
		/// </remarks>
		IGameTweakCommon? Common
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AITargeting: 'GameTweakAITargeting' in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Blittable in Havana, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { IntervalBetweenAdditionalEnemiesTargetingPlayer: 1.0, FiringDelayAfterAquiringTarget: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, ReaquireTargetDistanceThreshold: 5.0, FiringDelayAfterReaquiringTarget: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, TimeUntilDamageFromStartOfFirstBurst: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, TimeUntilDamageTimeIsFullyRestored: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, AccuracyPenaltySettings: { SprintMultiplier: 2.0, CrouchMultiplier: 2.0, ProneMultiplier: 2.0, MovingVehicleMultiplier: 2.0, VehicleStillMultiplier: 2.0, SprintSpeed: 5.0, MovingVehicleSpeed: 5.0 }, TimeDelayFromTargetSpottedToAllowFire: 0.5, InitialAlertedMinTimeDelayToAllowFire: 2.0, InitialAlertedMaxTimeDelayToAllowFire: 5.0 } in Havana, { AccuracyPenaltySettings: { SprintMultiplier: 2.0, CrouchMultiplier: 2.0, ProneMultiplier: 2.0, MovingVehicleMultiplier: 2.0, VehicleStillMultiplier: 2.0, SprintSpeed: 5.0, MovingVehicleSpeed: 5.0 }, FiringDelayAfterAquiringTarget: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, FiringDelayAfterReaquiringTarget: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, TimeUntilDamageFromStartOfFirstBurst: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, TimeUntilDamageTimeIsFullyRestored: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, TimeUntilAccurateFromStartOfFirstDamage: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, TimeUntilAccurateTimeIsFullyRestored: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, ReaquireTargetDistanceThreshold: 5.0, AimingAtAngleThreshold: 5, MaxAttackersFrequencyModifier: 1.0 } in Incom, Walrus, { FiringDelayAfterAquiringTarget: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, ReaquireTargetDistanceThreshold: 5.0, FiringDelayAfterReaquiringTarget: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, TimeUntilDamageFromStartOfFirstBurst: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, TimeUntilDamageTimeIsFullyRestored: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, TimeUntilAccurateFromStartOfFirstDamage: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, TimeUntilAccurateTimeIsFullyRestored: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, AccuracyPenaltySettings: { SprintMultiplier: 2.0, CrouchMultiplier: 2.0, ProneMultiplier: 2.0, MovingVehicleMultiplier: 2.0, VehicleStillMultiplier: 2.0, SprintSpeed: 5.0, MovingVehicleSpeed: 5.0 }, AimingAtAngleThreshold: 5 } in Tunguska, Whiteshark, { IntervalBetweenAdditionalEnemiesTargetingPlayer: 1.0, FiringDelayAfterAquiringTarget: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, ReaquireTargetDistanceThreshold: 5.0, FiringDelayAfterReaquiringTarget: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, TimeUntilDamageFromStartOfFirstBurst: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, TimeUntilDamageTimeIsFullyRestored: { X0: 0.0, Y0: 0.0, X1: 1.0, Y1: 0.0 }, AccuracyPenaltySettings: { SprintMultiplier: 2.0, CrouchMultiplier: 2.0, ProneMultiplier: 2.0, MovingVehicleMultiplier: 2.0, VehicleStillMultiplier: 2.0, SprintSpeed: 5.0, MovingVehicleSpeed: 5.0 } } in Warsaw.<br/>
		/// </remarks>
		IGameTweakAITargeting? AITargeting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BucketSystemAiVsHuman: 'BucketSystemSettings' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IBucketSystemSettings? BucketSystemAiVsHuman
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BucketSystemAiVsAi: 'BucketSystemSettings' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IBucketSystemSettings? BucketSystemAiVsAi
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Panic: 'GameTweakPanicBehavior' in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Blittable in Havana, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { PrePanicTime: 0.7, TotalPanicTime: 5.0, PanicBlastRadiusPercentage: 0.7 } in Havana, Warsaw, { PrePanicTimeMin: 0.0, PrePanicTimeMax: 1.0, TotalPanicTime: 5.0, PanicBlastRadiusPercentage: 0.7, PanicOnGrenade: true, PanicOnWeaponSuppression: true, PanicOnVehicleSuppression: true } in Incom, Walrus, { PrePanicTime: 0.7, TotalPanicTime: 5.0, PanicBlastRadiusPercentage: 0.7, PanicOnGrenade: true, PanicOnWeaponSuppression: true, PanicOnVehicleSuppression: true } in Tunguska, Whiteshark.<br/>
		/// </remarks>
		IGameTweakPanicBehavior? Panic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Evasion: 'GameTweakEvadeBehavior' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IGameTweakEvadeBehavior? Evasion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blinded: 'GameTweakBlindedBehavior' in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Blittable in Havana, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { BlindedTime: 5.0, BlindedRadius: 10.0 } in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IGameTweakBlindedBehavior? Blinded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SideStep: 'CoverSideStepData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		ICoverSideStepData? SideStep
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoraleAffectors: 'AIMoraleAffectorData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IAIMoraleAffectorData? MoraleAffectors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AIDamage: 'GameTweakAIDamage' in Havana, Warsaw.<br/>
		/// Flags: Blittable in Havana, Warsaw.<br/>
		/// Default: { DamageBucketSizeHumanSquad: 300.0, DamageBucketSizeFriendlies: 300.0, DamageBucketSizeEnemies: 300.0, DamageFriendlyKillRange: 5.0, DamageToHumanModifier: 1.0 } in Havana, { DamageBucketSizeHumanSquad: 300.0, DamageBucketSizeFriendlies: 300.0, DamageBucketSizeEnemies: 300.0 } in Warsaw.<br/>
		/// </remarks>
		IGameTweakAIDamage AIDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BucketDamage: 'GameTweakBucketDamage' in Havana, Warsaw.<br/>
		/// Flags: none in Havana, Warsaw.<br/>
		/// Default: { PlayerDamageBucketTimes: null, EvasiveBucketTimeSettings: { SprintDamageBucketTimes: null, CrouchDamageBucketTimes: null, ProneDamageBucketTimes: null, MovingVehicleDamageBucketTimes: null, VehicleStillDamageBucketTimes: null, SprintSpeed: 5.0, MovingVehicleSpeed: 5.0 } } in Havana, Warsaw.<br/>
		/// </remarks>
		IGameTweakBucketDamage BucketDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Sniper: 'GameTweakSniper' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Havana, Tunguska, Warsaw, Whiteshark, Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { GlintToShotFiredDelay: 1.0, HideAfterShotDelay: 0.25, TimeUpBeforeScopeGlint: 0.25, TimeHidden: 2.0 } in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IGameTweakSniper Sniper
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TensionTimeSettings: 'GameTweakTensionTime' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { PoiSuspicionRequired: 100.0, SituationRadius: 15.0, FacingAngleDeg: 45.0, PhaseTwoTimeSec: 1.0, PhaseThreeTimeSec: 12.0, PhaseThreeMinTimeSec: 5.0, PhaseShowDownTimeSec: 1.0, ClosingDistance: 3.0, SuspicionIncFacing: 1.0, SuspicionIncMoving: 3.0, SuspicionIncSprinting: 5.0, SuspicionThresh: 10.0, NoVisTimeout: 10.0, TargetVisualLostTime: 2.0, SecondariesMaintainVisualThreshold: 2.0, MaxSecondary: 6, AdsToCombat: 0.25, PrimaryStopDistance: 10.0, SecondaryStopDistance: 20.0, SeparationDistance: 1.0, SecondarySlotsRepopulateDistance: 3.0, MaxPathLength: 40.0, SuspicionIncMovingTowardsModifier: 2.0, AutoStartCombatDistance: 4.0, PrincipalFarDistance: 15.0, SecondaryFarDistance: 10000.0, SecondarySelectionInterval: 0.25, MaxPhaseThreeHudValue: 0.9, PhaseThreeHudTaperDistance: 15.0, FreezeValidAboveDistance: 2.0, FreezeValidBelowDistance: 2.0, FreezeValidDistance: 30.0, FreezeSecondaryPullRadius: 40.0, FreezeTerminateDistance: 50.0, FreezeTargetNoLOSTimeoutTime: 5.0, FreezeTimeoutTime: 500.0, FreezeMaxSecondaryCount: 15, FreezeSuspicionIncreaseRate: 0.08, FreezeSuspicionDecayRate: 1.0, FreezeSuspicionIncreaseRateModifierPerSecondaryCount: 1.0, FreezeSuspicionIncreaseRateModifierPerSecond: 0.1, FreezeSuspicionUpdateDelayMinTime: 1.0, FreezeSuspicionUpdateDelayMaxTime: 4.0, FreezeSupportTargetRadius: 6.0, FreezeSupportMinDistanceFromHuman: 3.0, FreezeSupportMinDistanceFromTarget: 3.0, FreezeSupportTeleportDelay: 2.0, FreezeActivateDelay: 0.5 } in Havana.<br/>
		/// </remarks>
		IGameTweakTensionTime TensionTimeSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AISoundDefaults: 'BFAISoundDefaults' in Havana, 'AISoundDefaults' in Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Havana, Incom, Tunguska, Walrus.<br/>
		/// Default: { Sounds: null } in Havana, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		AISoundDefaultsUnion AISoundDefaults
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BucketDamageAiVsHuman: 'GameTweakBucketDamage' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { EvasiveBucketTimeSettings: { SprintDamageBucketTimes: null, CrouchDamageBucketTimes: null, ProneDamageBucketTimes: null, MovingVehicleDamageBucketTimes: null, VehicleStillDamageBucketTimes: null, SprintSpeed: 5.0, MovingVehicleSpeed: 5.0 }, PlayerDamageBucketTimes: null, DamageMultiplier: 1.0 } in Incom, Walrus, { PlayerDamageBucketTimes: null, EvasiveBucketTimeSettings: { SprintDamageBucketTimes: null, CrouchDamageBucketTimes: null, ProneDamageBucketTimes: null, MovingVehicleDamageBucketTimes: null, VehicleStillDamageBucketTimes: null, SprintSpeed: 5.0, MovingVehicleSpeed: 5.0 }, DamageMultiplier: 1.0 } in Tunguska, { PlayerDamageBucketTimes: null, EvasiveBucketTimeSettings: { SprintDamageBucketTimes: null, CrouchDamageBucketTimes: null, ProneDamageBucketTimes: null, MovingVehicleDamageBucketTimes: null, VehicleStillDamageBucketTimes: null, SprintSpeed: 5.0, MovingVehicleSpeed: 5.0 } } in Whiteshark.<br/>
		/// </remarks>
		IGameTweakBucketDamage BucketDamageAiVsHuman
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BucketDamageAiVsAi: 'GameTweakBucketDamage' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { EvasiveBucketTimeSettings: { SprintDamageBucketTimes: null, CrouchDamageBucketTimes: null, ProneDamageBucketTimes: null, MovingVehicleDamageBucketTimes: null, VehicleStillDamageBucketTimes: null, SprintSpeed: 5.0, MovingVehicleSpeed: 5.0 }, PlayerDamageBucketTimes: null, DamageMultiplier: 1.0 } in Incom, Walrus, { PlayerDamageBucketTimes: null, EvasiveBucketTimeSettings: { SprintDamageBucketTimes: null, CrouchDamageBucketTimes: null, ProneDamageBucketTimes: null, MovingVehicleDamageBucketTimes: null, VehicleStillDamageBucketTimes: null, SprintSpeed: 5.0, MovingVehicleSpeed: 5.0 }, DamageMultiplier: 1.0 } in Tunguska, { PlayerDamageBucketTimes: null, EvasiveBucketTimeSettings: { SprintDamageBucketTimes: null, CrouchDamageBucketTimes: null, ProneDamageBucketTimes: null, MovingVehicleDamageBucketTimes: null, VehicleStillDamageBucketTimes: null, SprintSpeed: 5.0, MovingVehicleSpeed: 5.0 } } in Whiteshark.<br/>
		/// </remarks>
		IGameTweakBucketDamage BucketDamageAiVsAi
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamSettings: 'TeamSettings[]' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IList<ITeamSettings> TeamSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
