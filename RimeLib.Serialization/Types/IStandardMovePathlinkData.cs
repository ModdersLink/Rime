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
	/// StandardMovePathlinkData, declared in Casablanca, Incom, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IStandardMovePathlinkData :
		IAIPathLinkData
	{
		/// <remarks>
		/// MoveData: 'AILocoMoveTaskData' in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Tunguska, Whiteshark.<br/>
		/// Default: { WantedPos: { x: -44444.0, y: -44444.0, z: -44444.0 }, WaitTime: 0.0, WorldAngle: -44.0, EnterPose: 3, ExitPose: 3, AlmostFinishedDistance: 5.2, OverrideAngle: false, UseClientPosition: false, OnlySignalAlmostFinishedWhenMovingTowardsWaypoint: false, AlignToEnd: false } in Casablanca, Tunguska, { WantedPos: { x: -44444.0, y: -44444.0, z: -44444.0 }, WaitTime: 0.0, WorldAngle: -44.0, StillTurnPrecision: 10.0, EnterPose: 3, ExitPose: 3, AlmostFinishedDistance: 5.2, OverrideAngle: false, UseClientPosition: false, OnlySignalAlmostFinishedWhenMovingTowardsWaypoint: false, AlignToEnd: false } in Incom, Walrus, { WantedPos: { x: -44444.0, y: -44444.0, z: -44444.0 }, WaitTime: 0.0, WorldAngle: -44.0, EnterPose: 3, ExitPose: 3, AlmostFinishedDistance: 5.2, OverrideAngle: false, UseClientPosition: false, OnlySignalAlmostFinishedWhenMovingTowardsWaypoint: false } in Whiteshark.<br/>
		/// </remarks>
		IAILocoMoveTaskData MoveData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
