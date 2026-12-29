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
	/// StarshipMovementConfig, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IStarshipMovementConfig :
		IStarshipBaseConfig
	{
		/// <remarks>
		/// GamepadInputConfig: 'StarshipMovementInputConfig' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { SteerPowerCurve: null, ThrottlePowerCurve: null, RollPowerCurve: null, InputKick: { SteerKickOverallStrength: 0.35, SteerKickMinimumSteerValue: 0.4, SteerKickMaximumSteerValue: 1.0, SteerKickMinimumInputVelocity: 0.2, SteerKickMaximumInputVelocity: 0.75, ThrottleInputKick: 0.2, RollInputKick: 0.2 }, YawAngleZone: 120.0, PitchAngleZone: 120.0, RollAngleZone: 120.0, ThrottleAngleZone: 90.0 } in Incom.<br/>
		/// </remarks>
		IStarshipMovementInputConfig GamepadInputConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControlDeadAxisTurnRates: 'Vec3' in Incom.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Incom.<br/>
		/// </remarks>
		IVec3 ControlDeadAxisTurnRates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AxisRotationVelocityLimits: 'Vec3' in Incom.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom.<br/>
		/// Default: { x: 200.0, y: 200.0, z: 200.0 } in Incom.<br/>
		/// </remarks>
		IVec3 AxisRotationVelocityLimits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JoystickInputConfig: 'StarshipMovementInputConfig' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { SteerPowerCurve: null, ThrottlePowerCurve: null, RollPowerCurve: null, InputKick: { SteerKickOverallStrength: 0.35, SteerKickMinimumSteerValue: 0.4, SteerKickMaximumSteerValue: 1.0, SteerKickMinimumInputVelocity: 0.2, SteerKickMaximumInputVelocity: 0.75, ThrottleInputKick: 0.2, RollInputKick: 0.2 }, YawAngleZone: 120.0, PitchAngleZone: 120.0, RollAngleZone: 120.0, ThrottleAngleZone: 90.0 } in Incom.<br/>
		/// </remarks>
		IStarshipMovementInputConfig JoystickInputConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EngineAccelerationRates: 'Float32[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<float> EngineAccelerationRates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EngineAccelerationDriftForces: 'Float32[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<float> EngineAccelerationDriftForces
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EngineAccelerationRatesFactor: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? EngineAccelerationRatesFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EngineAccelerationDriftForcesFactor: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? EngineAccelerationDriftForcesFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EngineDecelerationDriftForcesFactor: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? EngineDecelerationDriftForcesFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EngineDecelerationRates: 'Float32[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<float> EngineDecelerationRates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EngineDecelerationRatesFactor: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? EngineDecelerationRatesFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EngineDeadDecelerationRate: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? EngineDeadDecelerationRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccelerationBySpeedCurve: 'StarshipMovementCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipMovementCurve? AccelerationBySpeedCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecelerationBySpeedCurve: 'StarshipMovementCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipMovementCurve? DecelerationBySpeedCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSpeeds: 'Float32[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<float> MaxSpeeds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSpeedsFactor: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? MaxSpeedsFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinSpeed: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? MinSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SteerRateThrottle: 'IncomAttributeVec3' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeVec3? SteerRateThrottle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EngineEnergyRegen: 'Float32[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<float> EngineEnergyRegen
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AxisTurnRates: 'Vec3[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IVec3> AxisTurnRates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AxisTurnRatesFactor: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? AxisTurnRatesFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AxisTurnRatesLerpFactor: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? AxisTurnRatesLerpFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurnTorques: 'IncomAttributeVec3' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeVec3? TurnTorques
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RollDegreePerSec: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? RollDegreePerSec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawRollDampingTime: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? YawRollDampingTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RollTorqueDampFactorCurve: 'StarshipMovementCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipMovementCurve? RollTorqueDampFactorCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurnRateBySpeedCurves: 'StarshipMovementCurve[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IStarshipMovementCurve?> TurnRateBySpeedCurves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurnRateBySpeedCurveFloorModifier: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? TurnRateBySpeedCurveFloorModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurnRateByDecelerationSpeedCurve: 'StarshipMovementCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipMovementCurve? TurnRateByDecelerationSpeedCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RollTurnRateBySpeedCurve: 'StarshipMovementCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipMovementCurve? RollTurnRateBySpeedCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SteerRates: 'IncomAttributeVec3' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeVec3? SteerRates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SteerRateRoll: 'IncomAttributeVec3' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeVec3? SteerRateRoll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RollRateByRollAngVelCurve: 'StarshipMovementCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipMovementCurve? RollRateByRollAngVelCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TorqueByInputCurve: 'StarshipMovementCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipMovementCurve? TorqueByInputCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxRollResponseAngle: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? MaxRollResponseAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RollWithYawRate: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? RollWithYawRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AfterburnerEngineAccelerationRate: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? AfterburnerEngineAccelerationRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AfterburnerDecelerationFactor: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? AfterburnerDecelerationFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AfterburnerMaxSpeed: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? AfterburnerMaxSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AfterburnerAxisTurnRate: 'IncomAttributeVec3' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeVec3? AfterburnerAxisTurnRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AfterburnerTurnRateBySpeedCurve: 'StarshipMovementCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipMovementCurve? AfterburnerTurnRateBySpeedCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AfterburnerEnginePowerChargeLevel: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? AfterburnerEnginePowerChargeLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AfterburnerChargeRate: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? AfterburnerChargeRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AfterburnerChargeRateFactorCurve: 'StarshipMovementCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipMovementCurve? AfterburnerChargeRateFactorCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivatedAfterburnerDecayRate: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? ActivatedAfterburnerDecayRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoseAfterburnerDecayRate: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? LoseAfterburnerDecayRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AfterburnerActivationCost: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? AfterburnerActivationCost
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AfterburnerRechargeCooldown: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? AfterburnerRechargeCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DriftAxisTurnRate: 'IncomAttributeVec3' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeVec3? DriftAxisTurnRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DriftDecelerationFactor: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? DriftDecelerationFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DriftActivationCost: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? DriftActivationCost
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DriftTransitionTime: 'IncomAttributeFloat' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IIncomAttributeFloat? DriftTransitionTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrottleFrictionCurve: 'StarshipMovementCurve' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipMovementCurve? ThrottleFrictionCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MouseSteeringInputConfigs: 'StarshipMouseSteeringInputConfigs' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStarshipMouseSteeringInputConfigs? MouseSteeringInputConfigs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MouseInputKick: 'StarshipMovementInputKickConfig' in Incom.<br/>
		/// Flags: Blittable | Homogeneous in Incom.<br/>
		/// Default: { SteerKickOverallStrength: 0.35, SteerKickMinimumSteerValue: 0.4, SteerKickMaximumSteerValue: 1.0, SteerKickMinimumInputVelocity: 0.2, SteerKickMaximumInputVelocity: 0.75, ThrottleInputKick: 0.2, RollInputKick: 0.2 } in Incom.<br/>
		/// </remarks>
		IStarshipMovementInputKickConfig MouseInputKick
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurningAccelerationDriftForce: 'Vec2' in Incom.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Incom.<br/>
		/// </remarks>
		IVec2 TurningAccelerationDriftForce
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EngineDecelerationDriftForce: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.0 in Incom.<br/>
		/// </remarks>
		float EngineDecelerationDriftForce
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AICatchUpAcelerationRateIncrease: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.0 in Incom.<br/>
		/// </remarks>
		float AICatchUpAcelerationRateIncrease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AICatchUpDecelerationRateIncrease: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.0 in Incom.<br/>
		/// </remarks>
		float AICatchUpDecelerationRateIncrease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AICatchUpSpeedIncrease: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.0 in Incom.<br/>
		/// </remarks>
		float AICatchUpSpeedIncrease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialThrottleRatio: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.625 in Incom.<br/>
		/// </remarks>
		float InitialThrottleRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EngineEnergyRegenDelay: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 5.0 in Incom.<br/>
		/// </remarks>
		float EngineEnergyRegenDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceAreaEngineAccelerationDriftForce: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 2000.0 in Incom.<br/>
		/// </remarks>
		float ForceAreaEngineAccelerationDriftForce
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurnRateBySpeedCurvesMaximumValue: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.0 in Incom.<br/>
		/// </remarks>
		float TurnRateBySpeedCurvesMaximumValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AfterburnerDriftBoostAccelerationForce: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.0 in Incom.<br/>
		/// </remarks>
		float AfterburnerDriftBoostAccelerationForce
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AfterburnerDriftBoostAccelerationForceTime: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 3.0 in Incom.<br/>
		/// </remarks>
		float AfterburnerDriftBoostAccelerationForceTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DriftInputDoubleClickDelay: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.25 in Incom.<br/>
		/// </remarks>
		float DriftInputDoubleClickDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DriftInputHoldDelay: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.1 in Incom.<br/>
		/// </remarks>
		float DriftInputHoldDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DriftFullMomentumAngle: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 45.0 in Incom.<br/>
		/// </remarks>
		float DriftFullMomentumAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AfterburnerDriftBoostDriftTransitionTime: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 1.5 in Incom.<br/>
		/// </remarks>
		float AfterburnerDriftBoostDriftTransitionTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrottleSpeedRate: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.7 in Incom.<br/>
		/// </remarks>
		float ThrottleSpeedRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrottleIncrementRepeatRate: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.2 in Incom.<br/>
		/// </remarks>
		float ThrottleIncrementRepeatRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrottleStepLerpRate: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.4 in Incom.<br/>
		/// </remarks>
		float ThrottleStepLerpRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputActionPitch: 'Int32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: -754024050 in Incom.<br/>
		/// </remarks>
		int InputActionPitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputActionYaw: 'Int32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: -1921408025 in Incom.<br/>
		/// </remarks>
		int InputActionYaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputActionRoll: 'Int32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 1018573301 in Incom.<br/>
		/// </remarks>
		int InputActionRoll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputActionThrottle: 'Int32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: -442021152 in Incom.<br/>
		/// </remarks>
		int InputActionThrottle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputActionAfterburner: 'Int32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: -350675376 in Incom.<br/>
		/// </remarks>
		int InputActionAfterburner
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AfterburnerGamepadActivationDelay: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.1 in Incom.<br/>
		/// </remarks>
		float AfterburnerGamepadActivationDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputActionDrift: 'Int32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: -767423163 in Incom.<br/>
		/// </remarks>
		int InputActionDrift
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputActionMouseRecenter: 'Int32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 1978018037 in Incom.<br/>
		/// </remarks>
		int InputActionMouseRecenter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MouseCursorScaleFactor: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.003 in Incom.<br/>
		/// </remarks>
		float MouseCursorScaleFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MouseRecenterSnapAreaSizeRatio: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.03 in Incom.<br/>
		/// </remarks>
		float MouseRecenterSnapAreaSizeRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MouseRecenterSnapDelay: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.1 in Incom.<br/>
		/// </remarks>
		float MouseRecenterSnapDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MouseCursorCenterDeadzone: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0.003 in Incom.<br/>
		/// </remarks>
		float MouseCursorCenterDeadzone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseRollWithYawRate: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: true in Incom.<br/>
		/// </remarks>
		bool UseRollWithYawRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClampRollTorqueOnNoRollInput: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool ClampRollTorqueOnNoRollInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MouseRecenterOnFreeLook: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: true in Incom.<br/>
		/// </remarks>
		bool MouseRecenterOnFreeLook
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
