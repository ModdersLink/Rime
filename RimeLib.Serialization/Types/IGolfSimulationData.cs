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
	/// GolfSimulationData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfSimulationData :
		IGameComponentData
	{
		/// <remarks>
		/// GravityVector: 'Vec3' in Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Talladega.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Talladega.<br/>
		/// </remarks>
		IVec3 GravityVector
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GolferAttributes: 'GolfPhysicsAttributes' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { ClubTypeRecoveryId: 1.0, Control: 100.0, Power: 100.0, Accuracy: 100.0, Recovery: 100.0, IsRecoveryBoostShotType: false } in Talladega.<br/>
		/// </remarks>
		IGolfPhysicsAttributes GolferAttributes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicalParameters: 'GolfBallPhysicalData' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { InverseMomentOfInertia: 119570.02, MomentOfInertia: 8.3633e-06, Radius: 0.021336, Mass: 0.04593, InverseMass: 21.772 } in Talladega.<br/>
		/// </remarks>
		IGolfBallPhysicalData PhysicalParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AirParameters: 'GolfBallAirFlightData' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Density: 1.2754, Viscosity: 1.983e-05 } in Talladega.<br/>
		/// </remarks>
		IGolfBallAirFlightData AirParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UniqueGolferId: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		int UniqueGolferId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GolferShotTrajectory: 'ShotTrajectory' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		ShotTrajectory GolferShotTrajectory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GreenMaterial: 'MaterialDecl' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Packed: 0 } in Talladega.<br/>
		/// </remarks>
		IMaterialDecl GreenMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CupBevelMaterial: 'MaterialDecl' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Packed: 0 } in Talladega.<br/>
		/// </remarks>
		IMaterialDecl CupBevelMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClubSubType: 'ClubSubtype' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		ClubSubtype ClubSubType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShotType: 'ShotTypeName' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		ShotTypeName ShotType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KillHeight: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0.0 in Talladega.<br/>
		/// </remarks>
		float KillHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GolfBallMaterial: 'MaterialDecl' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Packed: 0 } in Talladega.<br/>
		/// </remarks>
		IMaterialDecl GolfBallMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CupMaterial: 'MaterialDecl' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Packed: 0 } in Talladega.<br/>
		/// </remarks>
		IMaterialDecl CupMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClubID: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		int ClubID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsMannequin: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: false in Talladega.<br/>
		/// </remarks>
		bool IsMannequin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseKillHeight: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: false in Talladega.<br/>
		/// </remarks>
		bool UseKillHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsTurnBasedMode: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: false in Talladega.<br/>
		/// </remarks>
		bool IsTurnBasedMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
