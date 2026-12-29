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
	/// GolfBallState, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Talladega.<br/>
	/// </remarks>
	public interface IGolfBallState
	{
		/// <remarks>
		/// SwingInputParameters: 'SwingInputs' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { FeetPosition: { x: 0.0, y: 0.0, z: 0.0 }, GroundNormal: { x: 0.0, y: 1.0, z: 0.0 }, LaunchDirection: { x: 0.0, y: 0.0, z: 0.0 }, InitialPosition: { x: 0.0, y: 0.0, z: 0.0 }, GolferAttributes: { ClubTypeRecoveryId: 1.0, Control: 100.0, Power: 100.0, Accuracy: 100.0, Recovery: 100.0, IsRecoveryBoostShotType: false }, MishitData: { Mishit: 0.0, MishitRandomModifier: 0.0 }, MinUphillSlopeAngle: 3.0, MinDownhillSlopeAngle: 3.0, Shape: 0.0, ShotType: 0, ClubID: 0, ClubType: 0, Stance: 0.0, MaxUphillSlopeAddition: 30.0, MaxAngleChange: 0.0, PowerPercentage: 0.0, BallRadius: 0.0, GripPenalty: 0.0, TerrainSpeedMod: 1.0, MaxDownhillSlopeMultiple: 0.5, MaxUphillSlopeAngle: 45.0, BallMass: 0.0, ShotTrajectory: 1, MaxHeightDifference: 0.0, MaxDownhillSlopeAngle: 45.0 } in Talladega.<br/>
		/// </remarks>
		ISwingInputs SwingInputParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transform: 'LinearTransform' in Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Talladega.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Talladega.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlightInputParameters: 'GolfFlightInputs' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { WindFlightData: { WindVector: { x: 0.0, y: 0.0, z: 0.0 }, WindCoefficient: 1.4 }, MagnusFlightData: { DragCoefficientMultiplier: 0.025, LiftForce: 500.0, LiftCurveRatio: 1.0, SpinDecay: 0.9989 }, AirFlightData: { Density: 1.2754, Viscosity: 1.983e-05 } } in Talladega.<br/>
		/// </remarks>
		IGolfFlightInputs FlightInputParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LastCollisionSurfaceNormal: 'Vec3' in Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Talladega.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Talladega.<br/>
		/// </remarks>
		IVec3 LastCollisionSurfaceNormal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GravityVector: 'Vec3' in Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Talladega.<br/>
		/// Default: { x: 0.0, y: -9.81, z: 0.0 } in Talladega.<br/>
		/// </remarks>
		IVec3 GravityVector
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LinearVelocity: 'Vec3' in Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Talladega.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Talladega.<br/>
		/// </remarks>
		IVec3 LinearVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpinModifier: 'Vec3' in Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Talladega.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Talladega.<br/>
		/// </remarks>
		IVec3 SpinModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PinPosition: 'Vec3' in Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Talladega.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Talladega.<br/>
		/// </remarks>
		IVec3 PinPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LastCollisionVelocity: 'Vec3' in Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Talladega.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Talladega.<br/>
		/// </remarks>
		IVec3 LastCollisionVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AngularVelocity: 'Vec3' in Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Talladega.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Talladega.<br/>
		/// </remarks>
		IVec3 AngularVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BallPhysicalData: 'GolfBallPhysicalData' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { InverseMomentOfInertia: 119570.02, MomentOfInertia: 8.3633e-06, Radius: 0.021336, Mass: 0.04593, InverseMass: 21.772 } in Talladega.<br/>
		/// </remarks>
		IGolfBallPhysicalData BallPhysicalData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimulationGuid: 'Guid' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Talladega.<br/>
		/// </remarks>
		Guid SimulationGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GripPenalty: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0.0 in Talladega.<br/>
		/// </remarks>
		float GripPenalty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BallStopShortThresholdTicks: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		int BallStopShortThresholdTicks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LastCollisionRollingFriction: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0.0 in Talladega.<br/>
		/// </remarks>
		float LastCollisionRollingFriction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CupRadius: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0.053975 in Talladega.<br/>
		/// </remarks>
		float CupRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BallStopLongThresholdTicks: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		int BallStopLongThresholdTicks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StopCondition: 'GolfSimulationStopCondition' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		GolfSimulationStopCondition StopCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimRunType: 'GolfSimulationRunType' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		GolfSimulationRunType SimRunType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionCount: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		int CollisionCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CumulativeGameTime: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0.0 in Talladega.<br/>
		/// </remarks>
		float CumulativeGameTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NonVegetationCollisionCount: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		int NonVegetationCollisionCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeBelowKillHeight: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0.0 in Talladega.<br/>
		/// </remarks>
		float TimeBelowKillHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimStep: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		int SimStep
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpinModifierCount: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		int SpinModifierCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimState: 'GolfSimulationState' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 4 in Talladega.<br/>
		/// </remarks>
		GolfSimulationState SimState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeltaTime: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0.033333335 in Talladega.<br/>
		/// </remarks>
		float DeltaTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LieMaterial: 'GolfLie' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 31 in Talladega.<br/>
		/// </remarks>
		GolfLie LieMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CupDepth: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0.1016 in Talladega.<br/>
		/// </remarks>
		float CupDepth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LieDepth: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 1.0 in Talladega.<br/>
		/// </remarks>
		float LieDepth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseLiePenalty: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: true in Talladega.<br/>
		/// </remarks>
		bool UseLiePenalty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PinFilter: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: false in Talladega.<br/>
		/// </remarks>
		bool PinFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSlopeLie: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: true in Talladega.<br/>
		/// </remarks>
		bool UseSlopeLie
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimulationForShot: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: false in Talladega.<br/>
		/// </remarks>
		bool SimulationForShot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseClubInput: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: true in Talladega.<br/>
		/// </remarks>
		bool UseClubInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseWindInput: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: true in Talladega.<br/>
		/// </remarks>
		bool UseWindInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitCupBottom: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: false in Talladega.<br/>
		/// </remarks>
		bool HitCupBottom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSwingInput: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: false in Talladega.<br/>
		/// </remarks>
		bool UseSwingInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InCupRadius: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: false in Talladega.<br/>
		/// </remarks>
		bool InCupRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitWater: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: false in Talladega.<br/>
		/// </remarks>
		bool HitWater
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BallStopped: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: true in Talladega.<br/>
		/// </remarks>
		bool BallStopped
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsTeleporting: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: false in Talladega.<br/>
		/// </remarks>
		bool IsTeleporting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SendSimulationMessages: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: true in Talladega.<br/>
		/// </remarks>
		bool SendSimulationMessages
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsColliding: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: false in Talladega.<br/>
		/// </remarks>
		bool IsColliding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
