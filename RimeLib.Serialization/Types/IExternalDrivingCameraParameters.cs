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
	/// ExternalDrivingCameraParameters, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Excalibur, Genesis, Jupiter, Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface IExternalDrivingCameraParameters
	{
		/// <remarks>
		/// ImpactShakeParams: 'CameraImpactShake' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { HudShakeScalar: { x: 10.0, y: 10.0, z: 50.0 }, ShakeMagnitude: { x: 1.0, y: 1.0, z: 1.0 }, WobbleMagnitude: { x: 0.5, y: 0.5, z: 0.5 }, OrbitShakeDistanceAhead: 10.0, ForceScaling: 1.0, MaximumAmplitude: 2.0, MaxClosingVelocity: 60.0, WobbleCenteringFactor: 1.0, ClosingVelocityFactorPower: 0.75, MinClosingVelocity: 5.0, MaximumImpactOutput: 4.0, DropOffFactor: 0.165, MaximumFrequencyMultiplier: 30.0, OrbitShakeEnabled: false } in Excalibur, { HudShakeScalar: { x: 10.0, y: 10.0, z: 50.0 }, ShakeMagnitude: { x: 1.0, y: 1.0, z: 1.0 }, WobbleMagnitude: { x: 0.5, y: 0.5, z: 0.5 }, ClosingVelocityFactorPower: 0.75, DropOffFactor: 0.165, ForceScaling: 1.0, MaxClosingVelocity: 60.0, MaximumAmplitude: 2.0, MaximumFrequencyMultiplier: 30.0, MaximumImpactOutput: 4.0, MinClosingVelocity: 5.0, WobbleCenteringFactor: 1.0 } in Genesis, Jupiter, { HudShakeScalar: { x: 10.0, y: 10.0, z: 50.0 }, WobbleMagnitude: { x: 0.5, y: 0.5, z: 0.5 }, ShakeMagnitude: { x: 1.0, y: 1.0, z: 1.0 }, MinClosingVelocity: 5.0, ClosingVelocityFactorPower: 0.75, DropOffFactor: 0.165, MaximumAmplitude: 2.0, MaximumFrequencyMultiplier: 30.0, ForceScaling: 1.0, MaximumImpactOutput: 4.0, OrbitShakeDistanceAhead: 10.0, MaxClosingVelocity: 60.0, WobbleCenteringFactor: 1.0, OrbitShakeEnabled: false } in Roboto.<br/>
		/// </remarks>
		ICameraImpactShake ImpactShakeParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalPivotPosition: 'Vec3' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.96 } in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IVec3 LocalPivotPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalLookAtPositionOffset: 'Vec3' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur.<br/>
		/// </remarks>
		IVec3 LocalLookAtPositionOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalRestPosition: 'Vec3' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: { x: 0.0, y: 1.65, z: -4.6 } in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IVec3 LocalRestPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalPivotPositionOffset: 'Vec3' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur.<br/>
		/// </remarks>
		IVec3 LocalPivotPositionOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CenteringSprings: 'Vec3' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: { x: 0.55, y: 0.09, z: 1.0 } in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IVec3 CenteringSprings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalLookAtPosition: 'Vec3' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: { x: 0.0, y: 1.15, z: 0.96 } in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IVec3 LocalLookAtPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalRestPositionOffset: 'Vec3' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur.<br/>
		/// </remarks>
		IVec3 LocalRestPositionOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultShakeEffect: 'CameraGameplayShakeEffect' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { Translation: { X: { Amplitude: 1.0, UpperTranslationLimit: 1.0, OutwardsDamping: 3.0, InwardsDamping: 0.1, LowerTranslationLimit: -1.0, SpringCoefficient: 100.0, InvertForceDirection: false }, Y: { Amplitude: 1.0, UpperTranslationLimit: 1.0, OutwardsDamping: 3.0, InwardsDamping: 0.1, LowerTranslationLimit: -1.0, SpringCoefficient: 100.0, InvertForceDirection: false }, Z: { Amplitude: 1.0, UpperTranslationLimit: 1.0, OutwardsDamping: 3.0, InwardsDamping: 0.1, LowerTranslationLimit: -1.0, SpringCoefficient: 100.0, InvertForceDirection: false }, Amplitude: 1.0 }, Rotation: { Pitch: { SpringCoefficient: 100.0, MaximumAngle: 3.0, Amplitude: 1.0, Damping: 3.0, MinimumAngle: -3.0, InvertForceDirection: false }, Roll: { SpringCoefficient: 100.0, MaximumAngle: 3.0, Amplitude: 1.0, Damping: 3.0, MinimumAngle: -3.0, InvertForceDirection: false }, Yaw: { SpringCoefficient: 100.0, MaximumAngle: 3.0, Amplitude: 1.0, Damping: 3.0, MinimumAngle: -3.0, InvertForceDirection: false }, Amplitude: 1.0 } } in Excalibur.<br/>
		/// </remarks>
		ICameraGameplayShakeEffect DefaultShakeEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccelerationMovement: 'AccelerationMovement' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { BackwardmovementLimitTopSpeed: 50.0, AccelerationBasedBackwardMovementLimit: -2.5, UpwardAccelerationScaling: 1.75, DownwardAccelerationScaling: 1.5, AccelerationBasedForwardMovementLimit: 0.5, SpeedBasedBackwardMovementLimit: 0.0, UpwardMovementLimit: 2.5, ForwardAccelerationScaling: 2.0, BackwardAccelerationScaling: 2.5, BackwardMovementLimitStartSpeed: 0.0, DownwardMovementLimit: -1.2 } in Excalibur, { AccelerationBasedBackwardMovementLimit: -2.5, AccelerationBasedForwardMovementLimit: 0.5, BackwardAccelerationScaling: 2.5, BackwardMovementLimitStartSpeed: 0.0, BackwardmovementLimitTopSpeed: 50.0, DownwardAccelerationScaling: 1.5, DownwardMovementLimit: -1.2, ForwardAccelerationScaling: 2.0, SpeedBasedBackwardMovementLimit: 0.0, UpwardAccelerationScaling: 1.75, UpwardMovementLimit: 2.5 } in Genesis, Jupiter, { UpwardMovementLimit: 2.5, UpwardAccelerationScaling: 1.75, BackwardAccelerationScaling: 2.5, DownwardAccelerationScaling: 1.5, BackwardMovementLimitStartSpeed: 0.0, ForwardAccelerationScaling: 2.0, DownwardMovementLimit: -1.2, AccelerationBasedForwardMovementLimit: 0.5, BackwardmovementLimitTopSpeed: 50.0, SpeedBasedBackwardMovementLimit: 0.0, AccelerationBasedBackwardMovementLimit: -2.5 } in Roboto.<br/>
		/// </remarks>
		IAccelerationMovement AccelerationMovement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedBasedMovement: 'SpeedBasedMovement' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { HighSpeedShakeParams: { Power: 2.0, MinimumSpeedForShake: 100.0, Amplitude: 1.2, Frequency: 1.0, MaximumSpeedForShake: 180.0 }, SpeedBasedMovementTopSpeed: 50.0, SpeedBasedMovementStartSpeed: 0.0, HighSpeedLookAtPositionHeight: 1.45, HighSpeedBackwardMovementLimit: -1.0, HighSpeedRestPositionHeight: 1.75 } in Excalibur, { HighSpeedShakeParams: { Amplitude: 1.2, Frequency: 1.0, MaximumSpeedForShake: 180.0, MinimumSpeedForShake: 100.0, Power: 2.0 }, HighSpeedBackwardMovementLimit: -1.0, HighSpeedLookAtPositionHeight: 1.45, HighSpeedRestPositionHeight: 1.75, SpeedBasedMovementStartSpeed: 0.0, SpeedBasedMovementTopSpeed: 50.0 } in Genesis, Jupiter, { HighSpeedShakeParams: { MaximumSpeedForShake: 180.0, Power: 2.0, Frequency: 1.0, MinimumSpeedForShake: 100.0, Amplitude: 1.2 }, HighSpeedRestPositionHeight: 1.75, HighSpeedBackwardMovementLimit: -1.0, SpeedBasedMovementTopSpeed: 50.0, HighSpeedLookAtPositionHeight: 1.45, SpeedBasedMovementStartSpeed: 0.0 } in Roboto.<br/>
		/// </remarks>
		ISpeedBasedMovement SpeedBasedMovement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EngineJitterShakeParams: 'CameraShakeParameters' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { ZWobbleMagnitudeDegs: 1.15, WobbleCenteringFactor: 0.11, ZShakeMagnitudeDegs: 0.0, XShakeMagnitudeDegs: 0.06, OrbitShakeDistanceAhead: 10.0, XWobbleMagnitudeDegs: 1.15, YWobbleMagnitudeDegs: 1.15, YShakeMagnitudeDegs: 0.06, OrbitShakeEnabled: false } in Excalibur.<br/>
		/// </remarks>
		ICameraShakeParameters EngineJitterShakeParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NitrousShakeParams: 'CameraShakeParameters' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { ZWobbleMagnitudeDegs: 1.15, WobbleCenteringFactor: 0.11, ZShakeMagnitudeDegs: 0.0, XShakeMagnitudeDegs: 0.06, OrbitShakeDistanceAhead: 10.0, XWobbleMagnitudeDegs: 1.15, YWobbleMagnitudeDegs: 1.15, YShakeMagnitudeDegs: 0.06, OrbitShakeEnabled: false } in Excalibur.<br/>
		/// </remarks>
		ICameraShakeParameters NitrousShakeParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawSpringModification: 'YawSpringModification' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { TightYawSpring: 0.075, DecayRate: 0.01, LowSpeed: 0.0, LooseYawSpring: 0.05, HighAngularVelocity: 10.0, HighSpeed: 100.0, LowAngularVelocity: 10.0 } in Excalibur, { DecayRate: 0.01, HighAngularVelocity: 10.0, HighSpeed: 100.0, LooseYawSpring: 0.05, LowAngularVelocity: 10.0, LowSpeed: 0.0, TightYawSpring: 0.075 } in Genesis, Jupiter, { HighAngularVelocity: 10.0, LooseYawSpring: 0.05, LowAngularVelocity: 10.0, TightYawSpring: 0.075, HighSpeed: 100.0, LowSpeed: 0.0, DecayRate: 0.01 } in Roboto.<br/>
		/// </remarks>
		IYawSpringModification YawSpringModification
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraRoll: 'CameraRoll' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { RollAngleChangeIntensity: 2.5, CameraRollFactorPower: 2.5, MinimumLateralAccelerationforRoll: 10.0, MaximumRollAngle: 4.7, MaximumAngularVelocityforRollAngleIncrease: 2.5, MaximumLateralAccelerationforRollAngleIncrease: 30.0, MinimumAngularVelocityforRoll: 0.2 } in Excalibur, { CameraRollFactorPower: 2.5, MaximumAngularVelocityforRollAngleIncrease: 2.5, MaximumLateralAccelerationforRollAngleIncrease: 30.0, MaximumRollAngle: 4.7, MinimumAngularVelocityforRoll: 0.2, MinimumLateralAccelerationforRoll: 10.0, RollAngleChangeIntensity: 2.5 } in Genesis, Jupiter, { MaximumAngularVelocityforRollAngleIncrease: 2.5, MaximumRollAngle: 4.7, MinimumAngularVelocityforRoll: 0.2, RollAngleChangeIntensity: 2.5, MaximumLateralAccelerationforRollAngleIncrease: 30.0, MinimumLateralAccelerationforRoll: 10.0, CameraRollFactorPower: 2.5 } in Roboto.<br/>
		/// </remarks>
		ICameraRoll CameraRoll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecelerationPitchChange: 'DecelerationPitchChange' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { PitchChangeIntensity: 1.75, PitchChangeCurvePower: 2.25, MaximumDecelerationForPitchChange: 12.0, MaximumPitchChange: 4.5, MinimumDecelerationForPitchChange: 2.0 } in Excalibur, { MaximumDecelerationForPitchChange: 12.0, MaximumPitchChange: 4.5, MinimumDecelerationForPitchChange: 2.0, PitchChangeCurvePower: 2.25, PitchChangeIntensity: 1.75 } in Genesis, Jupiter, { MinimumDecelerationForPitchChange: 2.0, PitchChangeIntensity: 1.75, MaximumPitchChange: 4.5, PitchChangeCurvePower: 2.25, MaximumDecelerationForPitchChange: 12.0 } in Roboto.<br/>
		/// </remarks>
		IDecelerationPitchChange DecelerationPitchChange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GradientAdjustments: 'CameraGradientAdjustment' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Downwards: { LookAtAngleScalar: 1.0, RestPositionScalar: 1.0 }, Upwards: { LookAtAngleScalar: 1.0, RestPositionScalar: 1.0 }, MaximumGradient: 10.0 } in Excalibur, Genesis, Jupiter, { Upwards: { RestPositionScalar: 1.0, LookAtAngleScalar: 1.0 }, Downwards: { RestPositionScalar: 1.0, LookAtAngleScalar: 1.0 }, MaximumGradient: 10.0 } in Roboto.<br/>
		/// </remarks>
		ICameraGradientAdjustment GradientAdjustments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedBasedHeightChange: 'SpeedBasedHeightChange' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { LookAtPositionHeightAtMaxSpeed: 1.45, RestPositionHeightAtMaxSpeed: 1.75 } in Excalibur, Genesis, Jupiter, { RestPositionHeightAtMaxSpeed: 1.75, LookAtPositionHeightAtMaxSpeed: 1.45 } in Roboto.<br/>
		/// </remarks>
		ISpeedBasedHeightChange SpeedBasedHeightChange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalPivotPositionCount: 'Int32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 3 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		int LocalPivotPositionCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalRestPositionCount: 'Int32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 3 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		int LocalRestPositionCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NitrousAdditionalFOV: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 15.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float NitrousAdditionalFOV
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceNoiseMultiplier: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 4.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float SurfaceNoiseMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CenteringSpringsCount: 'Int32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 3 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		int CenteringSpringsCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinFieldOfView: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 70.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float MinFieldOfView
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FOV_Increase_Start_Speed_MPH: 'Int32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		int FOV_Increase_Start_Speed_MPH
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FOV_Increase_End_Speed_MPH: 'Int32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 125 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		int FOV_Increase_End_Speed_MPH
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalLookAtPositionCount: 'Int32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 3 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		int LocalLookAtPositionCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawDriftSpring: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.05 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float YawDriftSpring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxFieldOfView: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 95.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float MaxFieldOfView
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
