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
	/// RaceVehicleConfigData, declared in Excalibur, Genesis, Jupiter, NFS12, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
	/// </remarks>
	public interface IRaceVehicleConfigData :
		IDataContainerPolicyAsset,
		IDataContainer
	{
		/// <summary>
		/// The type of RaceVehicleConfigData.EngineUpgrades, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRaceVehicleEngineUpgradesData?: 'RaceVehicleEngineUpgradesData' from Excalibur, Roboto.<br/>
		/// IList&lt;IRaceVehiclePerformanceModifierData?&gt;: 'RaceVehiclePerformanceModifierData[]' from Jupiter.<br/>
		/// </remarks>
		public union EngineUpgradesUnion(IRaceVehicleEngineUpgradesData?, IList<IRaceVehiclePerformanceModifierData?>);

		/// <remarks>
		/// FenderRL: 'Vec3' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur.<br/>
		/// </remarks>
		IVec3 FenderRL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpoilerL: 'Vec3' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur.<br/>
		/// </remarks>
		IVec3 SpoilerL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExhaustL1: 'Vec3' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur.<br/>
		/// </remarks>
		IVec3 ExhaustL1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExhaustR1: 'Vec3' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur.<br/>
		/// </remarks>
		IVec3 ExhaustR1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExhaustR2: 'Vec3' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur.<br/>
		/// </remarks>
		IVec3 ExhaustR2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FenderFR: 'Vec3' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur.<br/>
		/// </remarks>
		IVec3 FenderFR
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TaillightL: 'Vec3' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur.<br/>
		/// </remarks>
		IVec3 TaillightL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FenderRR: 'Vec3' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur.<br/>
		/// </remarks>
		IVec3 FenderRR
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpoilerR: 'Vec3' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur.<br/>
		/// </remarks>
		IVec3 SpoilerR
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoofL: 'Vec3' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur.<br/>
		/// </remarks>
		IVec3 RoofL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TaillightR: 'Vec3' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur.<br/>
		/// </remarks>
		IVec3 TaillightR
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExhaustL2: 'Vec3' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur.<br/>
		/// </remarks>
		IVec3 ExhaustL2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RoofR: 'Vec3' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur.<br/>
		/// </remarks>
		IVec3 RoofR
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FenderFL: 'Vec3' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur.<br/>
		/// </remarks>
		IVec3 FenderFL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PerformanceModifiers: 'RaceVehiclePerformanceModifiersData' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IRaceVehiclePerformanceModifiersData? PerformanceModifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EngineUpgrades: 'RaceVehicleEngineUpgradesData' in Excalibur, Roboto, 'RaceVehiclePerformanceModifierData[]' in Jupiter.<br/>
		/// Flags: none in Excalibur, Jupiter, Roboto.<br/>
		/// </remarks>
		EngineUpgradesUnion EngineUpgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForcedInductionUpgrades: 'RaceVehicleForcedInductionUpgradesData' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IRaceVehicleForcedInductionUpgradesData? ForcedInductionUpgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XBike: 'RaceVehicleXBikeConfigData' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IRaceVehicleXBikeConfigData? XBike
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnroadUpgrades: 'RaceVehicleUpgradeConfigData[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IRaceVehicleUpgradeConfigData?> OnroadUpgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transmission: 'RaceVehicleTransmissionConfigData' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IRaceVehicleTransmissionConfigData? Transmission
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DragUpgrades: 'RaceVehicleUpgradeConfigData[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IRaceVehicleUpgradeConfigData?> DragUpgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PerformanceModifierData: 'RaceVehiclePerformanceModifierData[]' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IList<IRaceVehiclePerformanceModifierData?> PerformanceModifierData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Item1Upgrades: 'RaceVehicleUpgradeConfigData[]' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IList<IRaceVehicleUpgradeConfigData?> Item1Upgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Steering: 'RaceVehicleSteeringConfigData' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IRaceVehicleSteeringConfigData? Steering
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TCS: 'RaceVehicleTCSConfigData' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IRaceVehicleTCSConfigData? TCS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OffroadUpgrades: 'RaceVehicleUpgradeConfigData[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IRaceVehicleUpgradeConfigData?> OffroadUpgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Suspension: 'RaceVehicleSuspensionConfigData' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IRaceVehicleSuspensionConfigData? Suspension
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ABS: 'RaceVehicleABSConfigData' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IRaceVehicleABSConfigData? ABS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DriftUpgrades: 'RaceVehicleUpgradeConfigData[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IRaceVehicleUpgradeConfigData?> DriftUpgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Chassis: 'RaceVehicleChassisConfigData' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IRaceVehicleChassisConfigData? Chassis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GripUpgrades: 'RaceVehicleUpgradeConfigData[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IRaceVehicleUpgradeConfigData?> GripUpgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ESC: 'RaceVehicleESCConfigData' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IRaceVehicleESCConfigData? ESC
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tumble: 'RaceVehicleTumbleConfigData' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IRaceVehicleTumbleConfigData? Tumble
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TuningAssets: 'RaceVehicleTuningAssets' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IRaceVehicleTuningAssets? TuningAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Aerodynamics: 'RaceVehicleAerodynamicsConfigData' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IRaceVehicleAerodynamicsConfigData? Aerodynamics
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Drift: 'RaceVehicleDriftConfigData' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IRaceVehicleDriftConfigData? Drift
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Brakes: 'RaceVehicleBrakesConfigData' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IRaceVehicleBrakesConfigData? Brakes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForcedInduction: 'RaceVehicleForcedInductionConfigData' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IRaceVehicleForcedInductionConfigData? ForcedInduction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tire: 'RaceVehicleTireConfigData' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IRaceVehicleTireConfigData? Tire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Engine: 'RaceVehicleEngineConfigData' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IRaceVehicleEngineConfigData? Engine
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FightUpgrades: 'RaceVehicleUpgradeConfigData[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IRaceVehicleUpgradeConfigData?> FightUpgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SteeringWheel: 'RaceVehicleSteeringWheelConfigData' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IRaceVehicleSteeringWheelConfigData? SteeringWheel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XCar: 'RaceVehicleXCarConfigData' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IRaceVehicleXCarConfigData? XCar
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Input: 'VehicleInputData' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { RollInertiaInDuration: 0.0, PitchInertiaMinRatio: 0.2, BrakeDeadzone: 0.0, YawDeadzone: 0.0, RollInertiaOutDuration: 0.0, YawInertiaInDuration: 0.0, ThrottleDeadzone: 0.0, RollInertiaMinRatio: 0.2, YawInertiaMinRatio: 0.2, BrakeInertiaMinRatio: 0.2, ThrottleInertiaOutDuration: 0.0, BrakeInertiaInDuration: 0.0, BrakeInertiaOutDuration: 0.0, PitchDeadzone: 0.0, ThrottleInertiaInDuration: 0.0, PitchInertiaInDuration: 0.0, PitchInertiaOutDuration: 0.0, RollDeadzone: 0.0, ThrottleInertiaMinRatio: 0.2, YawInertiaOutDuration: 0.0 } in Excalibur, { ThrottleDeadzone: 0.0, BrakeDeadzone: 0.0, YawDeadzone: 0.0, PitchDeadzone: 0.0, RollDeadzone: 0.0, ThrottleInertiaOutDuration: 0.0, ThrottleInertiaInDuration: 0.0, ThrottleInertiaMinRatio: 0.2, BrakeInertiaOutDuration: 0.0, BrakeInertiaInDuration: 0.0, BrakeInertiaMinRatio: 0.2, YawInertiaOutDuration: 0.0, YawInertiaInDuration: 0.0, YawInertiaMinRatio: 0.2, PitchInertiaOutDuration: 0.0, PitchInertiaInDuration: 0.0, PitchInertiaMinRatio: 0.2, RollInertiaOutDuration: 0.0, RollInertiaInDuration: 0.0, RollInertiaMinRatio: 0.2 } in Genesis, Jupiter, { RollInertiaOutDuration: 0.0, YawInertiaMinRatio: 0.2, ThrottleDeadzone: 0.0, PitchDeadzone: 0.0, PitchInertiaInDuration: 0.0, BrakeInertiaOutDuration: 0.0, ThrottleInertiaInDuration: 0.0, RollInertiaInDuration: 0.0, RollInertiaMinRatio: 0.2, ThrottleInertiaMinRatio: 0.2, YawInertiaInDuration: 0.0, YawInertiaOutDuration: 0.0, ThrottleInertiaOutDuration: 0.0, BrakeInertiaMinRatio: 0.2, RollDeadzone: 0.0, PitchInertiaOutDuration: 0.0, YawDeadzone: 0.0, BrakeInertiaInDuration: 0.0, PitchInertiaMinRatio: 0.2, BrakeDeadzone: 0.0 } in Roboto.<br/>
		/// </remarks>
		IVehicleInputData Input
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleModeAtReset: 'VehicleMode' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		VehicleMode VehicleModeAtReset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleScoringTopSpeedMPH: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 140.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float VehicleScoringTopSpeedMPH
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StockTopSpeed: 'Float32' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 0.0 in Excalibur, Roboto.<br/>
		/// </remarks>
		float StockTopSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleModeChangeEnteringTime: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 1.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float VehicleModeChangeEnteringTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticFrictionBreakVelocityMod: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 1.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float StaticFrictionBreakVelocityMod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleModeChangeStoppingTime: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 1.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float VehicleModeChangeStoppingTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticFrictionBreakCollisionMod: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 1.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float StaticFrictionBreakCollisionMod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleModeChangeLeavingTime: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 3.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float VehicleModeChangeLeavingTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleModeChangeStartingTime: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 3.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float VehicleModeChangeStartingTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnginePosition: 'EnginePosition' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 2 in Excalibur, Roboto.<br/>
		/// </remarks>
		EnginePosition EnginePosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsATruck: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool IsATruck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsABike: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool IsABike
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsConvertible: 'Boolean' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: false in Excalibur, Roboto.<br/>
		/// </remarks>
		bool IsConvertible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Item2Upgrades: 'RaceVehicleUpgradeConfigData[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IRaceVehicleUpgradeConfigData?> Item2Upgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Item3Upgrades: 'RaceVehicleUpgradeConfigData[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IRaceVehicleUpgradeConfigData?> Item3Upgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Item4Upgrades: 'RaceVehicleUpgradeConfigData[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IRaceVehicleUpgradeConfigData?> Item4Upgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Item5Upgrades: 'RaceVehicleUpgradeConfigData[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IRaceVehicleUpgradeConfigData?> Item5Upgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransmissionUpgrades: 'RaceVehiclePerformanceModifierData[]' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IList<IRaceVehiclePerformanceModifierData?> TransmissionUpgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SteeringUpgrades: 'RaceVehiclePerformanceModifierData[]' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IList<IRaceVehiclePerformanceModifierData?> SteeringUpgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChassisUpgrades: 'RaceVehiclePerformanceModifierData[]' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IList<IRaceVehiclePerformanceModifierData?> ChassisUpgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactProtectionUpgrades: 'RaceVehiclePerformanceModifierData[]' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IList<IRaceVehiclePerformanceModifierData?> ImpactProtectionUpgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CarTuning: 'AttribSysCollection' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { ClassKey: 0, CollectionKey: 0 } in NFS12.<br/>
		/// </remarks>
		IAttribSysCollection CarTuning
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommonTuningContainer: 'CommonRaceVehicleConfigDataContainer' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		ICommonRaceVehicleConfigDataContainer? CommonTuningContainer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
