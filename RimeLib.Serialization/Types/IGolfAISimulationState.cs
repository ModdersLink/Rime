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
	/// GolfAISimulationState, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Talladega.<br/>
	/// </remarks>
	public interface IGolfAISimulationState
	{
		/// <remarks>
		/// SimState: 'GolfBallState' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { SwingInputParameters: { FeetPosition: { x: 0.0, y: 0.0, z: 0.0 }, GroundNormal: { x: 0.0, y: 1.0, z: 0.0 }, LaunchDirection: { x: 0.0, y: 0.0, z: 0.0 }, InitialPosition: { x: 0.0, y: 0.0, z: 0.0 }, GolferAttributes: { ClubTypeRecoveryId: 1.0, Control: 100.0, Power: 100.0, Accuracy: 100.0, Recovery: 100.0, IsRecoveryBoostShotType: false }, MishitData: { Mishit: 0.0, MishitRandomModifier: 0.0 }, MinUphillSlopeAngle: 3.0, MinDownhillSlopeAngle: 3.0, Shape: 0.0, ShotType: 0, ClubID: 0, ClubType: 0, Stance: 0.0, MaxUphillSlopeAddition: 30.0, MaxAngleChange: 0.0, PowerPercentage: 0.0, BallRadius: 0.0, GripPenalty: 0.0, TerrainSpeedMod: 1.0, MaxDownhillSlopeMultiple: 0.5, MaxUphillSlopeAngle: 45.0, BallMass: 0.0, ShotTrajectory: 1, MaxHeightDifference: 0.0, MaxDownhillSlopeAngle: 45.0 }, Transform: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } }, FlightInputParameters: { WindFlightData: { WindVector: { x: 0.0, y: 0.0, z: 0.0 }, WindCoefficient: 1.4 }, MagnusFlightData: { DragCoefficientMultiplier: 0.025, LiftForce: 500.0, LiftCurveRatio: 1.0, SpinDecay: 0.9989 }, AirFlightData: { Density: 1.2754, Viscosity: 1.983e-05 } }, LastCollisionSurfaceNormal: { x: 0.0, y: 0.0, z: 0.0 }, GravityVector: { x: 0.0, y: -9.81, z: 0.0 }, LinearVelocity: { x: 0.0, y: 0.0, z: 0.0 }, SpinModifier: { x: 0.0, y: 0.0, z: 0.0 }, PinPosition: { x: 0.0, y: 0.0, z: 0.0 }, LastCollisionVelocity: { x: 0.0, y: 0.0, z: 0.0 }, AngularVelocity: { x: 0.0, y: 0.0, z: 0.0 }, BallPhysicalData: { InverseMomentOfInertia: 119570.02, MomentOfInertia: 8.3633e-06, Radius: 0.021336, Mass: 0.04593, InverseMass: 21.772 }, SimulationGuid: "00000000-0000-0000-0000-000000000000", GripPenalty: 0.0, BallStopShortThresholdTicks: 0, LastCollisionRollingFriction: 0.0, CupRadius: 0.053975, BallStopLongThresholdTicks: 0, StopCondition: 0, SimRunType: 0, CollisionCount: 0, CumulativeGameTime: 0.0, NonVegetationCollisionCount: 0, TimeBelowKillHeight: 0.0, SimStep: 0, SpinModifierCount: 0, SimState: 4, DeltaTime: 0.033333335, LieMaterial: 31, CupDepth: 0.1016, LieDepth: 1.0, UseLiePenalty: true, PinFilter: false, UseSlopeLie: true, SimulationForShot: false, UseClubInput: true, UseWindInput: true, HitCupBottom: false, UseSwingInput: false, InCupRadius: false, HitWater: false, BallStopped: true, IsTeleporting: false, SendSimulationMessages: true, IsColliding: false } in Talladega.<br/>
		/// </remarks>
		IGolfBallState SimState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetInfo: 'GolfAITargetData' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { TargetPosition: { x: 0.0, y: 0.0, z: 0.0 }, ShotShapeOverride: 0.0, PercentAlongSpline: 0.0, CourseManagementRating: 10, SafeLocationType: -1, EffectiveTargetDistance: 0.0, IsReachable: false, IsAimTarget: false, IsConsidered: false } in Talladega.<br/>
		/// </remarks>
		IGolfAITargetData TargetInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimulationPositionResult: 'Vec3' in Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Talladega.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Talladega.<br/>
		/// </remarks>
		IVec3 SimulationPositionResult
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
		/// CurrentClubMaxDistance: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0.0 in Talladega.<br/>
		/// </remarks>
		float CurrentClubMaxDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimulationRating: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0.0 in Talladega.<br/>
		/// </remarks>
		float SimulationRating
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FirstCollisionMaterial: 'GolfLie' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 31 in Talladega.<br/>
		/// </remarks>
		GolfLie FirstCollisionMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimulationLieResult: 'GolfLie' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 31 in Talladega.<br/>
		/// </remarks>
		GolfLie SimulationLieResult
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WasPinFlagFiltered: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: false in Talladega.<br/>
		/// </remarks>
		bool WasPinFlagFiltered
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
