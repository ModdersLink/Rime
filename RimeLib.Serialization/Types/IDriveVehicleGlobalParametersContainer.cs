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
	/// DriveVehicleGlobalParametersContainer, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IDriveVehicleGlobalParametersContainer :
		IAsset
	{
		/// <remarks>
		/// ImpactShakeParams: 'CameraImpactShake' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { HudShakeScalar: { x: 10.0, y: 10.0, z: 50.0 }, ShakeMagnitude: { x: 1.0, y: 1.0, z: 1.0 }, WobbleMagnitude: { x: 0.5, y: 0.5, z: 0.5 }, OrbitShakeDistanceAhead: 10.0, ForceScaling: 1.0, MaximumAmplitude: 2.0, MaxClosingVelocity: 60.0, WobbleCenteringFactor: 1.0, ClosingVelocityFactorPower: 0.75, MinClosingVelocity: 5.0, MaximumImpactOutput: 4.0, DropOffFactor: 0.165, MaximumFrequencyMultiplier: 30.0, OrbitShakeEnabled: false } in Excalibur.<br/>
		/// </remarks>
		ICameraImpactShake ImpactShakeParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccelerationMovement: 'AccelerationMovement' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { BackwardmovementLimitTopSpeed: 50.0, AccelerationBasedBackwardMovementLimit: -2.5, UpwardAccelerationScaling: 1.75, DownwardAccelerationScaling: 1.5, AccelerationBasedForwardMovementLimit: 0.5, SpeedBasedBackwardMovementLimit: 0.0, UpwardMovementLimit: 2.5, ForwardAccelerationScaling: 2.0, BackwardAccelerationScaling: 2.5, BackwardMovementLimitStartSpeed: 0.0, DownwardMovementLimit: -1.2 } in Excalibur.<br/>
		/// </remarks>
		IAccelerationMovement AccelerationMovement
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
		/// CameraRoll: 'CameraRoll' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { RollAngleChangeIntensity: 2.5, CameraRollFactorPower: 2.5, MinimumLateralAccelerationforRoll: 10.0, MaximumRollAngle: 4.7, MaximumAngularVelocityforRollAngleIncrease: 2.5, MaximumLateralAccelerationforRollAngleIncrease: 30.0, MinimumAngularVelocityforRoll: 0.2 } in Excalibur.<br/>
		/// </remarks>
		ICameraRoll CameraRoll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawSpringModification: 'YawSpringModification' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { TightYawSpring: 0.075, DecayRate: 0.01, LowSpeed: 0.0, LooseYawSpring: 0.05, HighAngularVelocity: 10.0, HighSpeed: 100.0, LowAngularVelocity: 10.0 } in Excalibur.<br/>
		/// </remarks>
		IYawSpringModification YawSpringModification
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GradientAdjustments: 'CameraGradientAdjustment' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { Downwards: { LookAtAngleScalar: 1.0, RestPositionScalar: 1.0 }, Upwards: { LookAtAngleScalar: 1.0, RestPositionScalar: 1.0 }, MaximumGradient: 10.0 } in Excalibur.<br/>
		/// </remarks>
		ICameraGradientAdjustment GradientAdjustments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HighSpeedShakeParams: 'HighSpeedShake' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { Power: 2.0, MinimumSpeedForShake: 100.0, Amplitude: 1.2, Frequency: 1.0, MaximumSpeedForShake: 180.0 } in Excalibur.<br/>
		/// </remarks>
		IHighSpeedShake HighSpeedShakeParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecelerationPitchChange: 'DecelerationPitchChange' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { PitchChangeIntensity: 1.75, PitchChangeCurvePower: 2.25, MaximumDecelerationForPitchChange: 12.0, MaximumPitchChange: 4.5, MinimumDecelerationForPitchChange: 2.0 } in Excalibur.<br/>
		/// </remarks>
		IDecelerationPitchChange DecelerationPitchChange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawSpring: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0.09 in Excalibur.<br/>
		/// </remarks>
		float YawSpring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DriftYawSpring: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0.05 in Excalibur.<br/>
		/// </remarks>
		float DriftYawSpring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchSpring: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0.55 in Excalibur.<br/>
		/// </remarks>
		float PitchSpring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedBasedMovementTopSpeed: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 100.0 in Excalibur.<br/>
		/// </remarks>
		float SpeedBasedMovementTopSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxFieldOfView: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 110.0 in Excalibur.<br/>
		/// </remarks>
		float MaxFieldOfView
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedBasedMovementStartSpeed: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0.0 in Excalibur.<br/>
		/// </remarks>
		float SpeedBasedMovementStartSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NitrousAdditionalFOV: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 5.0 in Excalibur.<br/>
		/// </remarks>
		float NitrousAdditionalFOV
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FOVIncreaseStartSpeedMPH: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 25.0 in Excalibur.<br/>
		/// </remarks>
		float FOVIncreaseStartSpeedMPH
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinFieldOfView: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 70.0 in Excalibur.<br/>
		/// </remarks>
		float MinFieldOfView
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FOVIncreaseEndSpeedMPH: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 150.0 in Excalibur.<br/>
		/// </remarks>
		float FOVIncreaseEndSpeedMPH
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceNoiseMultiplier: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 3.0 in Excalibur.<br/>
		/// </remarks>
		float SurfaceNoiseMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
