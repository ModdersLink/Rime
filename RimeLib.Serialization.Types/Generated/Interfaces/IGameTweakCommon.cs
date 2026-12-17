///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>GameTweakCommon, in Havana, Warsaw.</summary>
public interface IGameTweakCommon : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	float AlertTimeSpan { get; set; }
	/// <summary>In Havana.</summary>
	float AwareCloseProximityPenaltyMultiplier { get; set; }
	/// <summary>In Warsaw.</summary>
	float AwareCurveCentralAngle { get; set; }
	/// <summary>In Havana.</summary>
	float AwareInFreezePenaltyMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	float AwareSprintingPenaltyMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AwareStandingPenaltyMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	float AwareTimeSpan { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AwareToAlertTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ChargeGrenadeMaximumTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ChargeGrenadeMinimumTime { get; set; }
	/// <summary>In Havana.</summary>
	float CloseProximityDistance { get; set; }
	/// <summary>In Havana.</summary>
	float CombatGroupAlertNoLOSTimeOut { get; set; }
	/// <summary>In Havana.</summary>
	float CombatGroupAlertTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ConcealmentCoolDownTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ConcealmentDisableAtDistance { get; set; }
	/// <summary>In Havana.</summary>
	ITinyPiecewiseLinearCurve DistanceToAlertTimeCurveCloseProximity { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ITinyPiecewiseLinearCurve DistanceToAwareTimeCurveCentral { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ITinyPiecewiseLinearCurve DistanceToAwareTimeCurvePeripheral { get; set; }
	/// <summary>In Havana.</summary>
	ITinyPiecewiseLinearCurve DistanceToAwareTimeInSearchCurveCentral { get; set; }
	/// <summary>In Havana.</summary>
	ITinyPiecewiseLinearCurve DistanceToAwareTimeInSearchCurvePeripheral { get; set; }
	/// <summary>In Havana.</summary>
	ITinyPiecewiseLinearCurve DistanceToSuspicionRateCurveCentral { get; set; }
	/// <summary>In Havana.</summary>
	ITinyPiecewiseLinearCurve DistanceToSuspicionRateCurvePeripheral { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float EnemyMinTimeInMediumIntensity { get; set; }
	/// <summary>In Havana.</summary>
	float FriendliesAlertNoLOSTimeOut { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float GrenadeMaximumTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float GrenadeMinimumTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float HighIntensityRadius { get; set; }
	/// <summary>In Havana.</summary>
	int InvestigateSpamCountLimit { get; set; }
	/// <summary>In Havana.</summary>
	float InvestigateSpamTimeLimit { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxVehicleBookingDelayOnTokenAvailable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinVehicleBookingDelayOnTokenAvailable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PassiveTime { get; set; }
	/// <summary>In Havana.</summary>
	float SearchDuration { get; set; }
	/// <summary>In Havana.</summary>
	float SearchGunShotSoundDistanceLimit { get; set; }
	/// <summary>In Havana.</summary>
	int SearchSpamCountLimit { get; set; }
	/// <summary>In Havana.</summary>
	float SearchSpamTimeLimit { get; set; }
	/// <summary>In Havana.</summary>
	float SensingAllowedHeightDifferenceWhenInCloseSensing { get; set; }
	/// <summary>In Havana.</summary>
	float SensingCloseSensingDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SensingConeAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SensingConeAngleAbove { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SensingConeAngleBelow { get; set; }
	/// <summary>In Havana.</summary>
	float SensingConeAngleInvestigate { get; set; }
	/// <summary>In Havana.</summary>
	float SensingConeAngleInvestigateNightTime { get; set; }
	/// <summary>In Havana.</summary>
	float SensingConeAngleNightTime { get; set; }
	/// <summary>In Havana.</summary>
	float SensingConeAngleSearch { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SensingConeAngleWhenAlerted { get; set; }
	/// <summary>In Havana.</summary>
	float SensingConeFarTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SensingConeRange { get; set; }
	/// <summary>In Havana.</summary>
	float SensingConeRangeFarModifier { get; set; }
	/// <summary>In Havana.</summary>
	float SensingConeRangeInvestigate { get; set; }
	/// <summary>In Havana.</summary>
	float SensingConeRangeInvestigateNightTime { get; set; }
	/// <summary>In Havana.</summary>
	float SensingConeRangeNightTime { get; set; }
	/// <summary>In Havana.</summary>
	float SensingConeRangeSearch { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SensingConeRangeWhenAlerted { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SensingExplosionDistance { get; set; }
	/// <summary>In Havana.</summary>
	float SensingGasGrenadeDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SensingGrenadeDistance { get; set; }
	/// <summary>In Havana.</summary>
	float SensingHumanCrouchPoseVisionModifier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SensingHumanDrivenVehicleDistance { get; set; }
	/// <summary>In Havana.</summary>
	float SensingHumanPronePoseVisionModifier { get; set; }
	/// <summary>In Havana.</summary>
	float SensingPeripheralConeAngle { get; set; }
	/// <summary>In Havana.</summary>
	float SensingPeripheralConeAngleInvestigate { get; set; }
	/// <summary>In Havana.</summary>
	float SensingPeripheralConeAngleInvestigateNightTime { get; set; }
	/// <summary>In Havana.</summary>
	float SensingPeripheralConeAngleNightTime { get; set; }
	/// <summary>In Havana.</summary>
	float SensingPeripheralConeAngleSearch { get; set; }
	/// <summary>In Havana.</summary>
	float SensingPeripheralConeRange { get; set; }
	/// <summary>In Havana.</summary>
	float SensingPeripheralConeRangeInvestigate { get; set; }
	/// <summary>In Havana.</summary>
	float SensingPeripheralConeRangeInvestigateNightTime { get; set; }
	/// <summary>In Havana.</summary>
	float SensingPeripheralConeRangeNightTime { get; set; }
	/// <summary>In Havana.</summary>
	float SensingPeripheralConeRangeSearch { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SensingShotFiredDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int SimultaneousChargeCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int SimultaneousVehicleUsage { get; set; }
	/// <summary>In Havana.</summary>
	float SquadItemSupportHumanCriticalHealthRatio { get; set; }
	/// <summary>In Havana.</summary>
	float SquadItemSupportHumanDeathCooldownModifier { get; set; }
	/// <summary>In Havana.</summary>
	uint SquadItemSupportHumanDeathCooldownModifierCount { get; set; }
	/// <summary>In Havana.</summary>
	float SquadItemSupportMaxTime { get; set; }
	/// <summary>In Havana.</summary>
	float SquadItemSupportMinTime { get; set; }
	/// <summary>In Havana.</summary>
	float SuspicionAwareToAlert { get; set; }
	/// <summary>In Havana.</summary>
	float SuspicionBeginVisionInvestigate { get; set; }
	/// <summary>In Havana.</summary>
	float SuspicionDecayRate { get; set; }
	/// <summary>In Havana.</summary>
	float SuspicionUnawareToAware { get; set; }
}
