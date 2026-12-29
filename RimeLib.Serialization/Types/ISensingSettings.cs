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
	/// SensingSettings, declared in Beyond, Contact, Glacier, Havana, MOHW, Morrison, PVZGW2, PVZGW3, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Glacier, Havana, MOHW, Morrison, PVZGW2, PVZGW3, Venice, Warsaw.<br/>
	/// </remarks>
	public interface ISensingSettings :
		ISystemSettings,
		IAsset,
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of SensingSettings.AttackerTrackTime, which differs between games.
		/// </summary>
		/// <remarks>
		/// double: 'Float64' from Contact, MOHW, PVZGW2, Venice.<br/>
		/// float: 'Float32' from PVZGW3.<br/>
		/// </remarks>
		public union AttackerTrackTimeUnion(double, float);

		/// <summary>
		/// The type of SensingSettings.DefaultTemplate, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// ISensingTemplateData?: 'SensingTemplateData' from Venice.<br/>
		/// </remarks>
		public union DefaultTemplateUnion(IDataContainer?, ISensingTemplateData?);

		/// <remarks>
		/// AudioStimStoredPerSense: 'UInt32' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 16 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		uint AudioStimStoredPerSense
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RaycastBudgetPerFrame: 'UInt32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 300 in Beyond, Morrison.<br/>
		/// </remarks>
		uint RaycastBudgetPerFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SensingCreationRealm: 'Realm' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 2 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		Realm SensingCreationRealm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAudioStimulusPerFrame: 'UInt32' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 512 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		uint MaxAudioStimulusPerFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxNumberOfVisionPositions: 'UInt32' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 3 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		uint MaxNumberOfVisionPositions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SenseEventMaxEvent: 'UInt32' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 2048 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		uint SenseEventMaxEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SensingUpdateRealm: 'Realm' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 1 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		Realm SensingUpdateRealm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SensibleRealm: 'Realm' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 2 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		Realm SensibleRealm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AverageNbAIInVisionCone: 'UInt32' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 8 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		uint AverageNbAIInVisionCone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisionModeSettings: 'VisionModeSettings' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IVisionModeSettings? VisionModeSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SensingTimeSpan: 'Float64' in Contact, MOHW, PVZGW2, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, MOHW, PVZGW2, Venice.<br/>
		/// Default: 0.5 in Contact, PVZGW2, Venice.<br/>
		/// </remarks>
		double SensingTimeSpan
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttackerTrackTime: 'Float64' in Contact, MOHW, PVZGW2, Venice, 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, MOHW, PVZGW2, PVZGW3, Venice.<br/>
		/// Default: 5.0 in Contact, PVZGW2, PVZGW3, Venice.<br/>
		/// </remarks>
		AttackerTrackTimeUnion AttackerTrackTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwareForgetTime: 'Float64' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 30.0 in Contact.<br/>
		/// </remarks>
		double AwareForgetTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LostForgetTime: 'Float64' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 60.0 in Contact.<br/>
		/// </remarks>
		double LostForgetTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeUntilUnseenIsLost: 'Float64' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 5.0 in Contact.<br/>
		/// </remarks>
		double TimeUntilUnseenIsLost
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoverThreatSpotRadius: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.5 in Contact.<br/>
		/// </remarks>
		float CoverThreatSpotRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CloseFireImpactDistance: 'Float32' in Contact, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, MOHW, Venice.<br/>
		/// Default: 10.0 in Contact, Venice.<br/>
		/// </remarks>
		float CloseFireImpactDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CloseExplosiveImpactDistance: 'Float32' in Contact, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, MOHW, Venice.<br/>
		/// Default: 40.0 in Contact, Venice.<br/>
		/// </remarks>
		float CloseExplosiveImpactDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CloseTrajectoryDistance: 'Float32' in Contact, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, MOHW, Venice.<br/>
		/// Default: 10.0 in Contact, Venice.<br/>
		/// </remarks>
		float CloseTrajectoryDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactSenseDistance: 'Float32' in Contact, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, MOHW, Venice.<br/>
		/// Default: 32.0 in Contact, Venice.<br/>
		/// </remarks>
		float ImpactSenseDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LOFAngle: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 25.0 in Contact.<br/>
		/// </remarks>
		float LOFAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Limits: 'SensingLimitsData' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { MaxVolume: 150.0, MaxSize: 20.0, MaxSpeed: 10.0, IdleLimits: { HearingDistance: 0.0, HearingCutoff: 0.0, ViewAngle: 0.0, ViewDistance: 0.0, PeripheralViewAngle: 0.0, PeripheralViewDistance: 0.0, PeripheralMovementCutoff: 0.0, SixthSenseDistance: 4.5 }, FallbackLimits: { HearingDistance: 0.0, HearingCutoff: 0.0, ViewAngle: 0.0, ViewDistance: 0.0, PeripheralViewAngle: 0.0, PeripheralViewDistance: 0.0, PeripheralMovementCutoff: 0.0, SixthSenseDistance: 4.5 }, CombatLimits: { HearingDistance: 0.0, HearingCutoff: 0.0, ViewAngle: 0.0, ViewDistance: 0.0, PeripheralViewAngle: 0.0, PeripheralViewDistance: 0.0, PeripheralMovementCutoff: 0.0, SixthSenseDistance: 4.5 }, BerserkLimits: { HearingDistance: 0.0, HearingCutoff: 0.0, ViewAngle: 0.0, ViewDistance: 0.0, PeripheralViewAngle: 0.0, PeripheralViewDistance: 0.0, PeripheralMovementCutoff: 0.0, SixthSenseDistance: 4.5 }, AlertLimits: { HearingDistance: 0.0, HearingCutoff: 0.0, ViewAngle: 0.0, ViewDistance: 0.0, PeripheralViewAngle: 0.0, PeripheralViewDistance: 0.0, PeripheralMovementCutoff: 0.0, SixthSenseDistance: 4.5 } } in Contact.<br/>
		/// </remarks>
		ISensingLimitsData Limits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackgroundLoudnessFactor: 'Float32' in Contact, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Venice.<br/>
		/// Default: 0.5 in Contact, Venice.<br/>
		/// </remarks>
		float BackgroundLoudnessFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MotionSizeFactor: 'Float32' in Contact, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Venice.<br/>
		/// Default: 1.0 in Contact, Venice.<br/>
		/// </remarks>
		float MotionSizeFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MotionSpeedFactor: 'Float32' in Contact, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Venice.<br/>
		/// Default: 1.0 in Contact, Venice.<br/>
		/// </remarks>
		float MotionSpeedFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MotionPeripheralityFactor: 'Float32' in Contact, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Venice.<br/>
		/// Default: 1.0 in Contact, Venice.<br/>
		/// </remarks>
		float MotionPeripheralityFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MotionDistanceFactor: 'Float32' in Contact, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Venice.<br/>
		/// Default: 1.0 in Contact, Venice.<br/>
		/// </remarks>
		float MotionDistanceFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoticeBullets: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool NoticeBullets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RaycastCommandPoolCreateParams: 'SensingCommandPoolCreateParams' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { GrowSize: 16, InitialSize: 64 } in Glacier.<br/>
		/// </remarks>
		ISensingCommandPoolCreateParams RaycastCommandPoolCreateParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisionCommandPoolCreateParams: 'SensingCommandPoolCreateParams' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { GrowSize: 16, InitialSize: 64 } in Glacier.<br/>
		/// </remarks>
		ISensingCommandPoolCreateParams VisionCommandPoolCreateParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAgentsPerSlicedAgentUpdate: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 10 in Glacier.<br/>
		/// </remarks>
		uint MaxAgentsPerSlicedAgentUpdate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAgentSensibleEvaluationCount: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1 in Glacier.<br/>
		/// </remarks>
		uint MaxAgentSensibleEvaluationCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxRays: 'Int32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 3 in Venice.<br/>
		/// </remarks>
		int MaxRays
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterVisionBoxSettings: 'VisionBoxSettings' in MOHW, Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// Default: { DecreaseXz: 0.2, LowerTop: 0.1, RaiseBottom: 0.5, RaiseBottomHuman: 0.7 } in Venice.<br/>
		/// </remarks>
		IVisionBoxSettings CharacterVisionBoxSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleVisionBoxSettings: 'VisionBoxSettings' in MOHW, Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// Default: { DecreaseXz: 0.2, LowerTop: 0.1, RaiseBottom: 0.5, RaiseBottomHuman: 0.7 } in Venice.<br/>
		/// </remarks>
		IVisionBoxSettings VehicleVisionBoxSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactSenseDistance_SilencedWeapon: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float ImpactSenseDistance_SilencedWeapon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxVolume: 'Float32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 150.0 in Venice.<br/>
		/// </remarks>
		float MaxVolume
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSize: 'Float32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 20.0 in Venice.<br/>
		/// </remarks>
		float MaxSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSpeed: 'Float32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 10.0 in Venice.<br/>
		/// </remarks>
		float MaxSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovementModifier: 'Float32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 0.02 in Venice.<br/>
		/// </remarks>
		float MovementModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnOutOfLOSRaycastHeight: 'Float32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 1.5 in Venice.<br/>
		/// </remarks>
		float SpawnOutOfLOSRaycastHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnOutOfLOSTraceDistance: 'Float32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 10.0 in Venice.<br/>
		/// </remarks>
		float SpawnOutOfLOSTraceDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnOutOfLOSRaycastDistance: 'Float32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 2.0 in Venice.<br/>
		/// </remarks>
		float SpawnOutOfLOSRaycastDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnOutOfLOSRadius: 'Float32' in MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, Venice.<br/>
		/// Default: 20.0 in Venice.<br/>
		/// </remarks>
		float SpawnOutOfLOSRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultTemplate: 'DataContainer' in MOHW, 'SensingTemplateData' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		DefaultTemplateUnion DefaultTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ViewAngle: 'Float32' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 0.0 in PVZGW2.<br/>
		/// </remarks>
		float ViewAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ViewDistance: 'Float32' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 0.0 in PVZGW2.<br/>
		/// </remarks>
		float ViewDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageTakenEventMaxTime: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 30.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float DamageTakenEventMaxTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ViewAngleNotAlert: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 45.0 in PVZGW3.<br/>
		/// </remarks>
		float ViewAngleNotAlert
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CategoriesICanSenseWhenForced: 'CategorySetFilterData' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		ICategorySetFilterData? CategoriesICanSenseWhenForced
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CategoriesICanSense: 'CategorySetFilterData' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		ICategorySetFilterData? CategoriesICanSense
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ViewDistanceAlertNotAware: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 100.0 in PVZGW3.<br/>
		/// </remarks>
		float ViewDistanceAlertNotAware
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BumpDistanceAware: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 4.0 in PVZGW3.<br/>
		/// </remarks>
		float BumpDistanceAware
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxNavReachableDistance: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.0 in PVZGW3.<br/>
		/// </remarks>
		float MaxNavReachableDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ViewDistanceNotAlert: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 50.0 in PVZGW3.<br/>
		/// </remarks>
		float ViewDistanceNotAlert
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ViewDistanceAlertAware: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.0 in PVZGW3.<br/>
		/// </remarks>
		float ViewDistanceAlertAware
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ViewAngleAlertNotAware: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 90.0 in PVZGW3.<br/>
		/// </remarks>
		float ViewAngleAlertNotAware
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemainAwareTime: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -1.0 in PVZGW3.<br/>
		/// </remarks>
		float RemainAwareTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToBecomeAlert: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1.0 in PVZGW3.<br/>
		/// </remarks>
		float TimeToBecomeAlert
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ViewDistanceReaction: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 100.0 in PVZGW3.<br/>
		/// </remarks>
		float ViewDistanceReaction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ViewAngleAlertAware: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.0 in PVZGW3.<br/>
		/// </remarks>
		float ViewAngleAlertAware
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ViewAngleReaction: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.0 in PVZGW3.<br/>
		/// </remarks>
		float ViewAngleReaction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckNavReachableIfNotAware: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool CheckNavReachableIfNotAware
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiresLineOfSight: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool RequiresLineOfSight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SmokeBlocksLineOfSight: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool SmokeBlocksLineOfSight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsNavReachableIfOutOfRange: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool IsNavReachableIfOutOfRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LineOfSightTestTime: 'Float64' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: 1.0 in Venice.<br/>
		/// </remarks>
		double LineOfSightTestTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VolumeModifier: 'Float32' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: 0.02 in Venice.<br/>
		/// </remarks>
		float VolumeModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LuckModifier: 'Float32' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: 0.25 in Venice.<br/>
		/// </remarks>
		float LuckModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SmokeSphereRadius: 'Float32' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: 5.0 in Venice.<br/>
		/// </remarks>
		float SmokeSphereRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SmokeSphereDuration: 'Float32' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: 5.0 in Venice.<br/>
		/// </remarks>
		float SmokeSphereDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
