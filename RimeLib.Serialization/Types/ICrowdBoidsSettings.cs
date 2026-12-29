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
	/// CrowdBoidsSettings, declared in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.<br/>
	/// </remarks>
	public interface ICrowdBoidsSettings :
		IAsset
	{
		/// <remarks>
		/// SideOffsetRange: 'Vec2' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Pamplona, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: { x: -1.0, y: 1.0 } in Excalibur, FC25, FC26, Madden25, Morrison, Pamplona, Roboto, Talladega, { X: -1.0, Y: 1.0 } in Glacier.<br/>
		/// </remarks>
		IVec2 SideOffsetRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvoidanceDistance: 'Vec2' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Pamplona, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.45, y: 1.65 } in Excalibur, FC25, FC26, Madden25, Morrison, Pamplona, Roboto, Talladega, { X: 0.45, Y: 1.65 } in Glacier.<br/>
		/// </remarks>
		IVec2 AvoidanceDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedRange: 'Vec2' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Pamplona, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: { x: 1.25, y: 1.45 } in Excalibur, FC25, FC26, Madden25, Morrison, Pamplona, Roboto, Talladega, { X: 1.25, Y: 1.45 } in Glacier.<br/>
		/// </remarks>
		IVec2 SpeedRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Behaviour: 'CrowdBoidsBehaviour' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Pamplona, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 1360714825 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega, 0 in Pamplona.<br/>
		/// </remarks>
		CrowdBoidsBehaviour Behaviour
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedOfFormation: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 1.35 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		float SpeedOfFormation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinSpeed: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		float MinSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeHorizon: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 3.0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		float TimeHorizon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurningRate: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Pamplona, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 200.0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Pamplona, Roboto, Talladega.<br/>
		/// </remarks>
		float TurningRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSpeed: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 3.0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		float MaxSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvoidanceSuppressDistance: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Pamplona, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 96.0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Pamplona, Roboto, Talladega.<br/>
		/// </remarks>
		float AvoidanceSuppressDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxNeighboursToAvoid: 'Int32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 10 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		int MaxNeighboursToAvoid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MemberRadius: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Pamplona, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0.5 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Pamplona, Roboto, Talladega.<br/>
		/// </remarks>
		float MemberRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SideOffsetDiscreteSteps: 'Int32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Pamplona, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Pamplona, Roboto, Talladega.<br/>
		/// </remarks>
		int SideOffsetDiscreteSteps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeHorizon4ShapeObstacles: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		float TimeHorizon4ShapeObstacles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeHorizon4DynamicObstacles: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 5.0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		float TimeHorizon4DynamicObstacles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Acceleration: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 2.0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		float Acceleration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxBlockedSpeed: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0.1 in Excalibur, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		float MaxBlockedSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistBetweenAgentsInRow: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0.7 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		float DistBetweenAgentsInRow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistBetweenRowsInFormation: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0.8 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		float DistBetweenRowsInFormation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumberOfAgentsPerRow: 'Int32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 5 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		int NumberOfAgentsPerRow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurningRateMode: 'BoidsTurningRateMode' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison.<br/>
		/// </remarks>
		BoidsTurningRateMode TurningRateMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxBlockedTime: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 5.0 in Excalibur, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		float MaxBlockedTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDistanceToAvoid: 'Float32' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 10.0 in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		float MaxDistanceToAvoid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoidsFormationIsActive: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		bool BoidsFormationIsActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockedAgentsTurnBack: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Excalibur, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		bool BlockedAgentsTurnBack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsUsingAdvancedAvoidance: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		bool IsUsingAdvancedAvoidance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvoidanceEnabled: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Pamplona, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: true in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Pamplona, Roboto, Talladega.<br/>
		/// </remarks>
		bool AvoidanceEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrustumCullSimulation: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: true in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		bool FrustumCullSimulation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseKdTreeForNeigboursSearch: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: true in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		bool UseKdTreeForNeigboursSearch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MemberArrivedEventEnabled: 'Boolean' in Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison, Pamplona, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, FC25, Madden25, Morrison, Pamplona, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Excalibur, FC25, FC26, Glacier, Madden25, Morrison, Pamplona, Roboto, Talladega.<br/>
		/// </remarks>
		bool MemberArrivedEventEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAcceleration: 'Float32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 1.0 in Pamplona.<br/>
		/// </remarks>
		float MaxAcceleration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDeceleration: 'Float32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 4.0 in Pamplona.<br/>
		/// </remarks>
		float MaxDeceleration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SideOffsetJitter: 'Float32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 0.0 in Pamplona.<br/>
		/// </remarks>
		float SideOffsetJitter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
