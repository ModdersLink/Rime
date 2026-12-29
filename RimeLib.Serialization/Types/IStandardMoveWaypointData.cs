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
	/// StandardMoveWaypointData, declared in Casablanca, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IStandardMoveWaypointData :
		IAbstractLocoWaypointData
	{
		/// <remarks>
		/// MoveTask: 'AILocoMoveTaskData' in Casablanca, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Havana, PVZGW1, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { WantedPos: { x: -44444.0, y: -44444.0, z: -44444.0 }, WaitTime: 0.0, WorldAngle: -44.0, EnterPose: 3, ExitPose: 3, AlmostFinishedDistance: 5.2, OverrideAngle: false, UseClientPosition: false, OnlySignalAlmostFinishedWhenMovingTowardsWaypoint: false, AlignToEnd: false } in Casablanca, Tunguska, { WantedPos: { x: -44444.0, y: -44444.0, z: -44444.0 }, WaitTime: 0.0, WorldAngle: -44.0, EnterPose: 3, ExitPose: 3, AlmostFinishedDistance: 5.2, OverrideAngle: false, UseWayPointRadiusAsAlmostFinishedDistance: true, UseClientPosition: false, OnlySignalAlmostFinishedWhenMovingTowardsWaypoint: false } in Havana, { WantedPos: { x: -44444.0, y: -44444.0, z: -44444.0 }, WaitTime: 0.0, WorldAngle: -44.0, StillTurnPrecision: 10.0, EnterPose: 3, ExitPose: 3, AlmostFinishedDistance: 5.2, OverrideAngle: false, UseClientPosition: false, OnlySignalAlmostFinishedWhenMovingTowardsWaypoint: false, AlignToEnd: false } in Incom, Walrus, { WantedPos: { x: -44444.0, y: -44444.0, z: -44444.0 }, WorldAngle: -44.0, WaitTime: 0.0, EnterPose: 3, ExitPose: 3, OverrideAngle: false, UseClientPosition: false } in NFS12, Venice, { WantedPos: { x: -44444.0, y: -44444.0, z: -44444.0 }, WaitTime: 0.0, WorldAngle: -44.0, EnterPose: 3, ExitPose: 3, AlmostFinishedDistance: 5.2, OverrideAngle: false, UseClientPosition: false, OnlySignalAlmostFinishedWhenMovingTowardsWaypoint: false } in PVZGW1, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IAILocoMoveTaskData MoveTask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
