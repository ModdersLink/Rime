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
	/// ExternalDrivingParametersEntityData, declared in Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IExternalDrivingParametersEntityData :
		IEntityData
	{
		/// <remarks>
		/// NitrousShakeParams: 'CameraShakeParameters' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { WobbleCenteringFactor: 0.11, XWobbleMagnitudeDegs: 1.15, YWobbleMagnitudeDegs: 1.15, ZWobbleMagnitudeDegs: 1.15, XShakeMagnitudeDegs: 0.06, YShakeMagnitudeDegs: 0.06, ZShakeMagnitudeDegs: 0.0 } in Genesis, Jupiter, { ZShakeMagnitudeDegs: 0.0, YShakeMagnitudeDegs: 0.06, YWobbleMagnitudeDegs: 1.15, XWobbleMagnitudeDegs: 1.15, XShakeMagnitudeDegs: 0.06, OrbitShakeDistanceAhead: 10.0, ZWobbleMagnitudeDegs: 1.15, WobbleCenteringFactor: 0.11, OrbitShakeEnabled: false } in Roboto.<br/>
		/// </remarks>
		ICameraShakeParameters NitrousShakeParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EngineJitterShakeParams: 'CameraShakeParameters' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { WobbleCenteringFactor: 0.11, XWobbleMagnitudeDegs: 1.15, YWobbleMagnitudeDegs: 1.15, ZWobbleMagnitudeDegs: 1.15, XShakeMagnitudeDegs: 0.06, YShakeMagnitudeDegs: 0.06, ZShakeMagnitudeDegs: 0.0 } in Genesis, Jupiter, { ZShakeMagnitudeDegs: 0.0, YShakeMagnitudeDegs: 0.06, YWobbleMagnitudeDegs: 1.15, XWobbleMagnitudeDegs: 1.15, XShakeMagnitudeDegs: 0.06, OrbitShakeDistanceAhead: 10.0, ZWobbleMagnitudeDegs: 1.15, WobbleCenteringFactor: 0.11, OrbitShakeEnabled: false } in Roboto.<br/>
		/// </remarks>
		ICameraShakeParameters EngineJitterShakeParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultShakeEffect: 'CameraGameplayShakeEffect' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Translation: { X: { Amplitude: 1.0, InwardsDamping: 0.1, LowerTranslationLimit: -1.0, OutwardsDamping: 3.0, SpringCoefficient: 100.0, UpperTranslationLimit: 1.0, InvertForceDirection: false }, Y: { Amplitude: 1.0, InwardsDamping: 0.1, LowerTranslationLimit: -1.0, OutwardsDamping: 3.0, SpringCoefficient: 100.0, UpperTranslationLimit: 1.0, InvertForceDirection: false }, Z: { Amplitude: 1.0, InwardsDamping: 0.1, LowerTranslationLimit: -1.0, OutwardsDamping: 3.0, SpringCoefficient: 100.0, UpperTranslationLimit: 1.0, InvertForceDirection: false }, Amplitude: 1.0 }, Rotation: { Pitch: { Amplitude: 1.0, Damping: 3.0, MaximumAngle: 3.0, MinimumAngle: -3.0, SpringCoefficient: 100.0, InvertForceDirection: false }, Roll: { Amplitude: 1.0, Damping: 3.0, MaximumAngle: 3.0, MinimumAngle: -3.0, SpringCoefficient: 100.0, InvertForceDirection: false }, Yaw: { Amplitude: 1.0, Damping: 3.0, MaximumAngle: 3.0, MinimumAngle: -3.0, SpringCoefficient: 100.0, InvertForceDirection: false }, Amplitude: 1.0 } } in Genesis, Jupiter, { Translation: { Y: { InwardsDamping: 0.1, OutwardsDamping: 3.0, SpringCoefficient: 100.0, LowerTranslationLimit: -1.0, UpperTranslationLimit: 1.0, Amplitude: 1.0, InvertForceDirection: false }, Z: { InwardsDamping: 0.1, OutwardsDamping: 3.0, SpringCoefficient: 100.0, LowerTranslationLimit: -1.0, UpperTranslationLimit: 1.0, Amplitude: 1.0, InvertForceDirection: false }, X: { InwardsDamping: 0.1, OutwardsDamping: 3.0, SpringCoefficient: 100.0, LowerTranslationLimit: -1.0, UpperTranslationLimit: 1.0, Amplitude: 1.0, InvertForceDirection: false }, Amplitude: 1.0 }, Rotation: { Roll: { MinimumAngle: -3.0, Damping: 3.0, MaximumAngle: 3.0, SpringCoefficient: 100.0, Amplitude: 1.0, InvertForceDirection: false }, Yaw: { MinimumAngle: -3.0, Damping: 3.0, MaximumAngle: 3.0, SpringCoefficient: 100.0, Amplitude: 1.0, InvertForceDirection: false }, Pitch: { MinimumAngle: -3.0, Damping: 3.0, MaximumAngle: 3.0, SpringCoefficient: 100.0, Amplitude: 1.0, InvertForceDirection: false }, Amplitude: 1.0 } } in Roboto.<br/>
		/// </remarks>
		ICameraGameplayShakeEffect DefaultShakeEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchSpring: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.55 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float PitchSpring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawSpring: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.09 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float YawSpring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraParameters: 'ExternalDrivingCameraParameters' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { ImpactShakeParams: { HudShakeScalar: { x: 10.0, y: 10.0, z: 50.0 }, ShakeMagnitude: { x: 1.0, y: 1.0, z: 1.0 }, WobbleMagnitude: { x: 0.5, y: 0.5, z: 0.5 }, ClosingVelocityFactorPower: 0.75, DropOffFactor: 0.165, ForceScaling: 1.0, MaxClosingVelocity: 60.0, MaximumAmplitude: 2.0, MaximumFrequencyMultiplier: 30.0, MaximumImpactOutput: 4.0, MinClosingVelocity: 5.0, WobbleCenteringFactor: 1.0 }, CenteringSprings: { x: 0.55, y: 0.09, z: 1.0 }, LocalLookAtPosition: { x: 0.0, y: 1.15, z: 0.96 }, LocalPivotPosition: { x: 0.0, y: 0.0, z: 0.96 }, LocalRestPosition: { x: 0.0, y: 1.65, z: -4.6 }, SpeedBasedMovement: { HighSpeedShakeParams: { Amplitude: 1.2, Frequency: 1.0, MaximumSpeedForShake: 180.0, MinimumSpeedForShake: 100.0, Power: 2.0 }, HighSpeedBackwardMovementLimit: -1.0, HighSpeedLookAtPositionHeight: 1.45, HighSpeedRestPositionHeight: 1.75, SpeedBasedMovementStartSpeed: 0.0, SpeedBasedMovementTopSpeed: 50.0 }, AccelerationMovement: { AccelerationBasedBackwardMovementLimit: -2.5, AccelerationBasedForwardMovementLimit: 0.5, BackwardAccelerationScaling: 2.5, BackwardMovementLimitStartSpeed: 0.0, BackwardmovementLimitTopSpeed: 50.0, DownwardAccelerationScaling: 1.5, DownwardMovementLimit: -1.2, ForwardAccelerationScaling: 2.0, SpeedBasedBackwardMovementLimit: 0.0, UpwardAccelerationScaling: 1.75, UpwardMovementLimit: 2.5 }, CameraRoll: { CameraRollFactorPower: 2.5, MaximumAngularVelocityforRollAngleIncrease: 2.5, MaximumLateralAccelerationforRollAngleIncrease: 30.0, MaximumRollAngle: 4.7, MinimumAngularVelocityforRoll: 0.2, MinimumLateralAccelerationforRoll: 10.0, RollAngleChangeIntensity: 2.5 }, YawSpringModification: { DecayRate: 0.01, HighAngularVelocity: 10.0, HighSpeed: 100.0, LooseYawSpring: 0.05, LowAngularVelocity: 10.0, LowSpeed: 0.0, TightYawSpring: 0.075 }, DecelerationPitchChange: { MaximumDecelerationForPitchChange: 12.0, MaximumPitchChange: 4.5, MinimumDecelerationForPitchChange: 2.0, PitchChangeCurvePower: 2.25, PitchChangeIntensity: 1.75 }, SpeedBasedHeightChange: { LookAtPositionHeightAtMaxSpeed: 1.45, RestPositionHeightAtMaxSpeed: 1.75 }, GradientAdjustments: { Downwards: { LookAtAngleScalar: 1.0, RestPositionScalar: 1.0 }, Upwards: { LookAtAngleScalar: 1.0, RestPositionScalar: 1.0 }, MaximumGradient: 10.0 }, MaxFieldOfView: 95.0, MinFieldOfView: 70.0, NitrousAdditionalFOV: 15.0, SurfaceNoiseMultiplier: 4.0, YawDriftSpring: 0.05, CenteringSpringsCount: 3, LocalLookAtPositionCount: 3, LocalPivotPositionCount: 3, LocalRestPositionCount: 3, FOV_Increase_End_Speed_MPH: 125, FOV_Increase_Start_Speed_MPH: 0 } in Genesis, Jupiter, { ImpactShakeParams: { HudShakeScalar: { x: 10.0, y: 10.0, z: 50.0 }, WobbleMagnitude: { x: 0.5, y: 0.5, z: 0.5 }, ShakeMagnitude: { x: 1.0, y: 1.0, z: 1.0 }, MinClosingVelocity: 5.0, ClosingVelocityFactorPower: 0.75, DropOffFactor: 0.165, MaximumAmplitude: 2.0, MaximumFrequencyMultiplier: 30.0, ForceScaling: 1.0, MaximumImpactOutput: 4.0, OrbitShakeDistanceAhead: 10.0, MaxClosingVelocity: 60.0, WobbleCenteringFactor: 1.0, OrbitShakeEnabled: false }, LocalRestPosition: { x: 0.0, y: 1.65, z: -4.6 }, CenteringSprings: { x: 0.55, y: 0.09, z: 1.0 }, LocalLookAtPosition: { x: 0.0, y: 1.15, z: 0.96 }, LocalPivotPosition: { x: 0.0, y: 0.0, z: 0.96 }, AccelerationMovement: { UpwardMovementLimit: 2.5, UpwardAccelerationScaling: 1.75, BackwardAccelerationScaling: 2.5, DownwardAccelerationScaling: 1.5, BackwardMovementLimitStartSpeed: 0.0, ForwardAccelerationScaling: 2.0, DownwardMovementLimit: -1.2, AccelerationBasedForwardMovementLimit: 0.5, BackwardmovementLimitTopSpeed: 50.0, SpeedBasedBackwardMovementLimit: 0.0, AccelerationBasedBackwardMovementLimit: -2.5 }, SpeedBasedMovement: { HighSpeedShakeParams: { MaximumSpeedForShake: 180.0, Power: 2.0, Frequency: 1.0, MinimumSpeedForShake: 100.0, Amplitude: 1.2 }, HighSpeedRestPositionHeight: 1.75, HighSpeedBackwardMovementLimit: -1.0, SpeedBasedMovementTopSpeed: 50.0, HighSpeedLookAtPositionHeight: 1.45, SpeedBasedMovementStartSpeed: 0.0 }, CameraRoll: { MaximumAngularVelocityforRollAngleIncrease: 2.5, MaximumRollAngle: 4.7, MinimumAngularVelocityforRoll: 0.2, RollAngleChangeIntensity: 2.5, MaximumLateralAccelerationforRollAngleIncrease: 30.0, MinimumLateralAccelerationforRoll: 10.0, CameraRollFactorPower: 2.5 }, YawSpringModification: { HighAngularVelocity: 10.0, LooseYawSpring: 0.05, LowAngularVelocity: 10.0, TightYawSpring: 0.075, HighSpeed: 100.0, LowSpeed: 0.0, DecayRate: 0.01 }, DecelerationPitchChange: { MinimumDecelerationForPitchChange: 2.0, PitchChangeIntensity: 1.75, MaximumPitchChange: 4.5, PitchChangeCurvePower: 2.25, MaximumDecelerationForPitchChange: 12.0 }, GradientAdjustments: { Upwards: { RestPositionScalar: 1.0, LookAtAngleScalar: 1.0 }, Downwards: { RestPositionScalar: 1.0, LookAtAngleScalar: 1.0 }, MaximumGradient: 10.0 }, SpeedBasedHeightChange: { RestPositionHeightAtMaxSpeed: 1.75, LookAtPositionHeightAtMaxSpeed: 1.45 }, FOV_Increase_Start_Speed_MPH: 0, LocalLookAtPositionCount: 3, YawDriftSpring: 0.05, LocalRestPositionCount: 3, SurfaceNoiseMultiplier: 4.0, MinFieldOfView: 70.0, FOV_Increase_End_Speed_MPH: 125, NitrousAdditionalFOV: 15.0, MaxFieldOfView: 95.0, CenteringSpringsCount: 3, LocalPivotPositionCount: 3 } in Roboto.<br/>
		/// </remarks>
		IExternalDrivingCameraParameters CameraParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraLocalRestPosition: 'Vec3' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: { x: 0.0, y: 1.65, z: -4.6 } in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IVec3 CameraLocalRestPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraLocalPivotPosition: 'Vec3' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.96 } in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IVec3 CameraLocalPivotPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraLocalLookAtPosition: 'Vec3' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: { x: 0.0, y: 1.15, z: 0.96 } in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IVec3 CameraLocalLookAtPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalRestPositionOffset: 'Vec3' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IVec3 LocalRestPositionOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalPivotPositionOffset: 'Vec3' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IVec3 LocalPivotPositionOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalLookAtPositionOffset: 'Vec3' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IVec3 LocalLookAtPositionOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RollSpring: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 1.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float RollSpring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinFieldOfView: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 70.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float MinFieldOfView
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxFieldOfView: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 95.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float MaxFieldOfView
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DriftYawSpring: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.05 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float DriftYawSpring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FOVIncreaseStartSpeedMPH: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float FOVIncreaseStartSpeedMPH
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FOVIncreaseEndSpeedMPH: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 125.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float FOVIncreaseEndSpeedMPH
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NitrousAdditionalFOV: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 15.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float NitrousAdditionalFOV
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceNoiseMultiplier: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 4.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float SurfaceNoiseMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
