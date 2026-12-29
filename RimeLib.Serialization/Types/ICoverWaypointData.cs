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
	/// CoverWaypointData, declared in Casablanca, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ICoverWaypointData :
		IAbstractLocoWaypointData
	{
		/// <remarks>
		/// CoverTask: 'AILocoCoverTaskData' in Casablanca, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Havana, PVZGW1, Tunguska, Warsaw, Whiteshark, none in MOHW, NFS12, Venice.<br/>
		/// Default: { WantedPos: { x: -44444.0, y: -44444.0, z: -44444.0 }, ThreatPosition: { x: 0.0, y: 0.0, z: 0.0 }, SideStepDesiredPosition: { x: -44444.0, y: -44444.0, z: -44444.0 }, CoverType: 0, CoverPose: 0, WaitTime: -1.0, WorldAngle: 0.0, PeekOut: 2, IdleBehavior: 0, ExitPose: 3, OffsetLength: 2.0, EnterStrategy: 0, ExitAngle: -44.0, DistanceToNextWaypoint: 0.0, AlignOffsetAlong: 0.5, AlignOffsetPerpendicular: 0.3, PrepareFireType: 7, SideStepDirection: 0, SideStepDesiredAngle: -44.0, ForceExitCover: false, UseClientPosition: false } in Casablanca, { WantedPos: { x: -44444.0, y: -44444.0, z: -44444.0 }, ThreatPosition: { x: 0.0, y: 0.0, z: 0.0 }, CoverType: 0, CoverPose: 0, WaitTime: -1.0, PeekTime: 2.0, PeekRandom: 1.5, WorldAngle: 0.0, PeekOut: 2, IdleBehavior: 0, ExitPose: 3, OffsetLength: 2.0, EnterStrategy: 0, ExitAngle: -44.0, DistanceToNextWaypoint: 0.0, AlignOffsetAlong: 0.5, AlignOffsetPerpendicular: 0.3, ExitStyle: 0, PrepareFireType: 7, ForceExitCover: false, UseClientPosition: false } in Havana, { WantedPos: { x: -44444.0, y: -44444.0, z: -44444.0 }, ThreatPosition: { x: 0.0, y: 0.0, z: 0.0 }, ExtraParams: { AnimationTime: 0.0, AnimationHeight: 0.0 }, CoverType: 0, CoverPose: 0, WaitTime: -1.0, WorldAngle: 0.0, PeekOut: 2, IdleBehavior: 0, ExitPose: 3, OffsetLength: 2.0, EnterStrategy: 0, ExitAngle: -44.0, DistanceToNextWaypoint: 0.0, AlignOffsetAlong: 0.5, AlignOffsetPerpendicular: 0.3, ExitStyle: 0, PrepareFireType: 7, SideStepDirection: 0, HoverDirection: 0, ForceExitCover: false, UseClientPosition: false } in Incom, Walrus, { WantedPos: { x: -44444.0, y: -44444.0, z: -44444.0 }, CoverPose: 0, WaitTime: 3.0, WorldAngle: 0.0, PeekOut: 2, ExitPose: 3, CoverType: 0, OffsetLength: 2.0, EnterStrategy: 0, ExitAngle: -44.0, DistanceToNextWaypoint: 0.0, PrepareFireType: 7, ExitCoverStrategy: 0, ExitOutAndAround: false, UseClientPosition: false, ThrowGrenade: false } in NFS12, { WantedPos: { x: -44444.0, y: -44444.0, z: -44444.0 }, ThreatPosition: { x: 0.0, y: 0.0, z: 0.0 }, CoverType: 0, CoverPose: 0, WaitTime: -1.0, WorldAngle: 0.0, PeekOut: 2, IdleBehavior: 0, ExitPose: 3, OffsetLength: 2.0, EnterStrategy: 0, ExitAngle: -44.0, DistanceToNextWaypoint: 0.0, AlignOffsetAlong: 0.5, AlignOffsetPerpendicular: 0.3, ExitStyle: 0, PrepareFireType: 7, ForceExitCover: false, UseClientPosition: false } in PVZGW1, Warsaw, { WantedPos: { x: -44444.0, y: -44444.0, z: -44444.0 }, ThreatPosition: { x: 0.0, y: 0.0, z: 0.0 }, CoverType: 0, CoverPose: 0, WaitTime: -1.0, WorldAngle: 0.0, PeekOut: 2, IdleBehavior: 0, ExitPose: 3, OffsetLength: 2.0, EnterStrategy: 0, ExitAngle: -44.0, DistanceToNextWaypoint: 0.0, ExtraParams: { AnimationTime: 0.0, AnimationHeight: 0.0 }, AlignOffsetAlong: 0.5, AlignOffsetPerpendicular: 0.3, ExitStyle: 0, PrepareFireType: 7, SideStepDirection: 0, HoverDirection: 0, ForceExitCover: false, UseClientPosition: false } in Tunguska, Whiteshark, { WantedPos: { x: -44444.0, y: -44444.0, z: -44444.0 }, ThreatPosition: { x: 0.0, y: 0.0, z: 0.0 }, CoverPose: 0, WaitTime: 3.0, PeekOut: 2, WorldAngle: 0.0, OffsetLength: 2.0, ExitPose: 3, ExitAngle: -44.0, DistanceToNextWaypoint: 0.0, CoverType: 0, EnterStrategy: 0, ExitStyle: 0, PrepareFireType: 7, ForceExitCover: false, UseClientPosition: false } in Venice.<br/>
		/// </remarks>
		IAILocoCoverTaskData CoverTask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProgressionMode: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? ProgressionMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowedToPlayPeeks: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool AllowedToPlayPeeks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideCoverIdleWaitTimes: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool OverrideCoverIdleWaitTimes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideCoverIdleWaitTimeUntilFirstPeek: 'FloatRange' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IFloatRange OverrideCoverIdleWaitTimeUntilFirstPeek
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideCoverIdleWaitTimeBetweenPeeks: 'FloatRange' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IFloatRange OverrideCoverIdleWaitTimeBetweenPeeks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
