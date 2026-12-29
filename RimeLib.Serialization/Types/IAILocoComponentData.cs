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
	/// AILocoComponentData, declared in Casablanca, Havana, Incom, MOHW, Morrison, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, Incom, MOHW, Morrison, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IAILocoComponentData :
		IIAILocoComponentData,
		IGameComponentData,
		IComponentData,
		IAILocoBaseComponentData
	{
		/// <remarks>
		/// FacingTargetPosition: 'Vec3' in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { x: -44444.0, y: -44444.0, z: -44444.0 } in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IVec3 FacingTargetPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Binding: 'AILocoBinding' in Casablanca, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Incom, Walrus, none in Havana, MOHW, NFS12, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: { FalseSignal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LocoTarget: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CurrentWaypointType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AttentionState: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EndPoseEnum: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CurrentPoseEnum: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnterExitPoseEnum: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetWaypointPosition: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetWaypointRadius: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetSpeedLevel: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CruiseSpeedLevel: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnableProceduralHeadAim: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIAction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Stopping: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Crouch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, { LocoTarget: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AttentionState: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EndPoseEnum: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CurrentPoseEnum: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnterExitPoseEnum: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RunStyle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetWaypointPosition: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetWaypointRadius: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetSpeedLevel: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CruiseSpeedLevel: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnableProceduralHeadAim: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, StrafingEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIAction01: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIAction02: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIAction03: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIAction04: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AITargetWorldAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OnNavMesh: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, NavMeshForward: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Havana, { LocoTarget: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AttentionState: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, NoInitialCombatReaction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EndPoseEnum: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CurrentPoseEnum: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnterExitPoseEnum: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RunStyle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetWaypointPosition: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetWaypointRadius: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetSpeedLevel: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CruiseSpeedLevel: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnableProceduralHeadAim: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIAction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ForceRelativeAimTurn: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ForceRelativeAimTurnAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Stopping: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnemyTargetDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Incom, Walrus, { LocoTarget: { AssetId: -1 }, AttentionState: { AssetId: -1 }, EndPoseEnum: { AssetId: -1 }, CurrentPoseEnum: { AssetId: -1 }, EnterExitPoseEnum: { AssetId: -1 }, RunStyle: { AssetId: -1 } } in NFS12, { LocoTarget: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AttentionState: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EndPoseEnum: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CurrentPoseEnum: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnterExitPoseEnum: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RunStyle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetWaypointPosition: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetWaypointRadius: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetSpeedLevel: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CruiseSpeedLevel: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnableProceduralHeadAim: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIAction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Stopping: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Tunguska, { LocoTarget: { AssetId: -1 }, AttentionState: { AssetId: -1 }, EndPoseEnum: { AssetId: -1 }, CurrentPoseEnum: { AssetId: -1 }, EnterExitPoseEnum: { AssetId: -1 }, RunStyle: { AssetId: -1 }, TargetWaypointPosition: { AssetId: -1 }, TargetSpeedLevel: { AssetId: -1 }, EnableProceduralHeadAim: { AssetId: -1 } } in Venice, { LocoTarget: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AttentionState: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EndPoseEnum: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CurrentPoseEnum: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnterExitPoseEnum: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RunStyle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetWaypointPosition: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetWaypointRadius: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetSpeedLevel: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CruiseSpeedLevel: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnableProceduralHeadAim: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Warsaw, { LocoTarget: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AttentionState: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EndPoseEnum: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CurrentPoseEnum: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnterExitPoseEnum: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RunStyle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetWaypointPosition: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetWaypointRadius: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetSpeedLevel: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CruiseSpeedLevel: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GroundNormal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnableProceduralHeadAim: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AIAction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Whiteshark.<br/>
		/// </remarks>
		IAILocoBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoverBinding: 'AILocoCoverBinding' in Casablanca, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Incom, Walrus, none in Havana, MOHW, NFS12, Tunguska, Venice, Warsaw, Whiteshark.<br/>
		/// Default: { PrepareFire: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PrepareChangedToTrue: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ThrowGrenade: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PeekOut: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IdleBehindCover: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PeekType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IdleTypePrevious: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IdleType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IdleTypeChanged: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CoverTypeEnum: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CoverFireStyle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnterCover: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExitCover: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CoverDistanceSmall: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CoverDistanceMedium: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DistanceScale: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AbsoluteDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AngleToNormal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DirectionToCoverVsAITrajectory: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CoverNormalVsAITrajectory: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OutAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExitCoverDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnterStrategy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TriggerStep: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsStepping: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SideStepDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SideStepFuturePose: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, { PrepareFire: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PrepareChangedToTrue: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ThrowGrenade: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PeekOut: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IdleBehindCover: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PeekType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IdleTypePrevious: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IdleType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IdleTypeChanged: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CoverTypeEnum: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CoverFireStyle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnterCover: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExitCover: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InvalidCover: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CoverDistanceSmall: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CoverDistanceMedium: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DistanceScale: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AbsoluteDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AngleToNormal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DirectionToCoverVsAITrajectory: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CoverNormalVsAITrajectory: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OutAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExitCoverDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ThreatAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, StopExitCoverOutAround: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnterStrategy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExitStyle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Havana, { PrepareFire: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PrepareChangedToTrue: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ThrowGrenade: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PeekOut: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IdleBehindCover: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PeekType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IdleTypePrevious: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IdleType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IdleTypeChanged: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CoverTypeEnum: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CoverFireStyle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnterCover: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExitCover: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CoverDistanceSmall: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CoverDistanceMedium: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DistanceScale: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AbsoluteDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AngleToNormal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DirectionToCoverVsAITrajectory: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CoverNormalVsAITrajectory: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OutAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExitCoverDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ThreatAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, StopExitCoverOutAround: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnterStrategy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExitStyle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CoverHoverAnimationBlocked: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CoverEnableHover: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CoverHoverHeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CoverHoverLeft: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CoverHoverRight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CoverHoverInSidefly: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CoverHoverDone: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TriggerStep: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsStepping: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SideStepDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SideStepFuturePose: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Incom, Tunguska, Walrus, Whiteshark, { PrepareFire: { AssetId: -1 }, ThrowGrenade: { AssetId: -1 }, PeekOut: { AssetId: -1 }, PeekType: { AssetId: -1 }, CoverTypeEnum: { AssetId: -1 }, CoverFireStyle: { AssetId: -1 }, EnterCover: { AssetId: -1 }, ExitCover: { AssetId: -1 }, IsCloseCover: { AssetId: -1 }, DistanceScale: { AssetId: -1 }, AbsoluteDistance: { AssetId: -1 }, AngleToNormal: { AssetId: -1 }, OutAngle: { AssetId: -1 }, ExitCoverOutAround: { AssetId: -1 }, ExitCoverOutQuick: { AssetId: -1 }, ExitCoverStrafing: { AssetId: -1 }, StopExitCoverOutAround: { AssetId: -1 }, EnterStrategy: { AssetId: -1 } } in NFS12, { PrepareFire: { AssetId: -1 }, ThrowGrenade: { AssetId: -1 }, PeekOut: { AssetId: -1 }, IdleBehindCover: { AssetId: -1 }, PeekType: { AssetId: -1 }, CoverTypeEnum: { AssetId: -1 }, CoverFireStyle: { AssetId: -1 }, EnterCover: { AssetId: -1 }, ExitCover: { AssetId: -1 }, IsCloseCover: { AssetId: -1 }, DistanceScale: { AssetId: -1 }, AbsoluteDistance: { AssetId: -1 }, AngleToNormal: { AssetId: -1 }, OutAngle: { AssetId: -1 }, ThreatAngle: { AssetId: -1 }, StopExitCoverOutAround: { AssetId: -1 }, EnterStrategy: { AssetId: -1 }, ExitStyle: { AssetId: -1 } } in Venice, { PrepareFire: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PrepareChangedToTrue: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ThrowGrenade: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PeekOut: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IdleBehindCover: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, PeekType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IdleTypePrevious: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IdleType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IdleTypeChanged: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CoverTypeEnum: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CoverFireStyle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnterCover: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExitCover: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CoverDistanceSmall: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CoverDistanceMedium: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DistanceScale: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AbsoluteDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AngleToNormal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DirectionToCoverVsAITrajectory: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CoverNormalVsAITrajectory: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OutAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExitCoverDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ThreatAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, StopExitCoverOutAround: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnterStrategy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExitStyle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Warsaw.<br/>
		/// </remarks>
		IAILocoCoverBinding CoverBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintStyle: 'AISprintStyle' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { SprintStyleEnumGameState: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca.<br/>
		/// </remarks>
		IAISprintStyle SprintStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultData: 'AIVaultData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IAIVaultData? VaultData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterStateBindings: 'AILocoCharacterStateBindings' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { PhysicsActive: null, EnableCharacterState: null, Transform: null, ClassicLocoYaw: null } in Casablanca.<br/>
		/// </remarks>
		IAILocoCharacterStateBindings CharacterStateBindings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationEntitySpacePriority: 'Int32' in Casablanca, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Havana, Incom, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		int AnimationEntitySpacePriority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WantedYaw: 'Float32' in Casablanca, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: -44.0 in Casablanca, Havana, Incom, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float WantedYaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WantedPitch: 'Float32' in Casablanca, Havana, Incom, MOHW, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, MOHW, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: -44.0 in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float WantedPitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimWithFifaLoco: 'Boolean' in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: false in Casablanca, true in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		bool AimWithFifaLoco
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FetchTargetFromComp: 'Boolean' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		bool FetchTargetFromComp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultBinding: 'AILocoVaultBinding' in Havana, Incom, MOHW, NFS12, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Havana, MOHW, NFS12, Tunguska, Venice, Warsaw, Whiteshark, Blittable in Incom, Walrus.<br/>
		/// Default: { Vault: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DistanceBeforeVault: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DistanceAfterVault: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HeightBeforeVault: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HeightAfterVault: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LengthOfVaultableObject: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VaultType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Havana, { Vault: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DistanceBeforeVault: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HeightBeforeVault: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, LengthOfVaultableObject: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HeightAfterVault: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DistanceAfterVault: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VaultType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Incom, Tunguska, Walrus, Warsaw, Whiteshark, { Vault: { AssetId: -1 }, DistanceBeforeVault: { AssetId: -1 }, HeightBeforeVault: { AssetId: -1 }, LengthOfVaultableObject: { AssetId: -1 }, HeightAfterVault: { AssetId: -1 }, DistanceAfterVault: { AssetId: -1 }, VaultType: { AssetId: -1 } } in NFS12, Venice.<br/>
		/// </remarks>
		IAILocoVaultBinding VaultBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrafeSettings: 'AILocoStrafeSettings' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { EnableStrafeDistanceToDestination: 2.5, EnableStrafeDistanceToTarget: 20.0, EnableStrafeDistanceToDestinationDuringCharge: 30.0 } in Havana.<br/>
		/// </remarks>
		IAILocoStrafeSettings StrafeSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DodgeSettings: 'AILocoDodgeSettings' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { MinDodgeDistance: 1.0, MaxDodgeDistance: 2.0 } in Havana.<br/>
		/// </remarks>
		IAILocoDodgeSettings DodgeSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CannedTurnsCheckDistance: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0.5 in Incom, Walrus.<br/>
		/// </remarks>
		float CannedTurnsCheckDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableHover: 'Boolean' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: true in Incom, Walrus.<br/>
		/// </remarks>
		bool EnableHover
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceToAimPos: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float DistanceToAimPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaterLocomotionDepth: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float WaterLocomotionDepth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaterCoverSpeedScale: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float WaterCoverSpeedScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimelineAliases: 'BWTimelineAliasMap' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IBWTimelineAliasMap? TimelineAliases
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TraversalActions: 'ActionBundleData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IActionBundleData? TraversalActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovementModes: 'DylanAILocoMovementMode[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IDylanAILocoMovementMode?> MovementModes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
