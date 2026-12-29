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
	/// MEMoverComponentData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMEMoverComponentData :
		IMoverComponentData
	{
		/// <remarks>
		/// AccelToHeightDeltaCurve: 'Vec4' in Contact.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 } in Contact.<br/>
		/// </remarks>
		IVec4 AccelToHeightDeltaCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoverComponentBinding: 'MEMoverComponentBinding' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { IsMantling: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsVaulting: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsDroppingDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsBoostingUpDown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsFacingTarget: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MovementStyle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsInCinematic: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AngleToEndTargetYaw: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AngleToEndTargetPitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EvadeSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EvadeDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HoveringHeightChangeSpeed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HoveringHeightChangeAcceleration: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HoveringHeightChangeDelta: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HoveringDistanceFromGround: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HoveringHeightDeltaFromAnimation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HoveringHeightOffsetFromAnimation: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsExoticTraversalRequested: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnumExoticTraversalRequested: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsInExoticTraversal: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExoticTraversalHeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExoticTraversalHeightExit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExoticTraversalHeightFull: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExoticTraversalDepth: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExoticTraversalDepthEntry: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExoticTraversalDepthExit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExoticTraversalEarlyDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExoticTraversalNextCornerDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExoticTraversalNextCornerAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ExoticTraversalNextCornerHeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Contact.<br/>
		/// </remarks>
		new IMEMoverComponentBinding MoverComponentBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovementStyles: 'MovementStyleData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMovementStyleData? MovementStyles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MultiNavLayer: 'MEMultiNavLayerData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMEMultiNavLayerData? MultiNavLayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinHeightOffset: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 4.0 in Contact.<br/>
		/// </remarks>
		float MinHeightOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHeightOffset: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 5.0 in Contact.<br/>
		/// </remarks>
		float MaxHeightOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinHeight: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1.0 in Contact.<br/>
		/// </remarks>
		float MinHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHeight: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 50.0 in Contact.<br/>
		/// </remarks>
		float MaxHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProbeHeight: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 2.0 in Contact.<br/>
		/// </remarks>
		float ProbeHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionSpeed: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 20.0 in Contact.<br/>
		/// </remarks>
		float CollisionSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XAxisDistanceToTarget: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 8.0 in Contact.<br/>
		/// </remarks>
		float XAxisDistanceToTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YAxisMaxAcceleration: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 10.0 in Contact.<br/>
		/// </remarks>
		float YAxisMaxAcceleration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StopDecceleration: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 2.0 in Contact.<br/>
		/// </remarks>
		float StopDecceleration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHeightChangeSpeed: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 5.0 in Contact.<br/>
		/// </remarks>
		float MaxHeightChangeSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionDistanceCheck: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 2.0 in Contact.<br/>
		/// </remarks>
		float CollisionDistanceCheck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionDistanceStepCheck: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.5 in Contact.<br/>
		/// </remarks>
		float CollisionDistanceStepCheck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CeilingClearance: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1.5 in Contact.<br/>
		/// </remarks>
		float CeilingClearance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoiseAmplitude: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float NoiseAmplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoiseFrequencyMin: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 3.0 in Contact.<br/>
		/// </remarks>
		float NoiseFrequencyMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoiseFrequencyMax: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 6.0 in Contact.<br/>
		/// </remarks>
		float NoiseFrequencyMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EvadeCSMStateRef: 'CSMStateReference' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ICSMStateReference? EvadeCSMStateRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LandingZoneSize: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1.0 in Contact.<br/>
		/// </remarks>
		float LandingZoneSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimelineVault: 'BWTimelineBase' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBWTimelineBase? TimelineVault
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimelineMantle: 'BWTimelineBase' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBWTimelineBase? TimelineMantle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimelineDropDown: 'BWTimelineBase' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBWTimelineBase? TimelineDropDown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimelineRailingDrop: 'BWTimelineBase' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBWTimelineBase? TimelineRailingDrop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimelineRailingClimb: 'BWTimelineBase' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBWTimelineBase? TimelineRailingClimb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimelineBoost: 'BWTimelineBase' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBWTimelineBase? TimelineBoost
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimelineBoostDown: 'BWTimelineBase' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBWTimelineBase? TimelineBoostDown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimelineGap: 'BWTimelineBase' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBWTimelineBase? TimelineGap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoverPosition: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef MoverPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ServerMoverPosition: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef ServerMoverPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsOnNavMesh: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef IsOnNavMesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredMotion: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef DesiredMotion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AppliedMotion: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef AppliedMotion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AppliedSpeed: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef AppliedSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AppliedRotation: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef AppliedRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AiTrajectory: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef AiTrajectory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NextCorner: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef NextCorner
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsIdle: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef IsIdle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPuppet: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef IsPuppet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsJumping: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef IsJumping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsClientMotion: 'AntRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact.<br/>
		/// </remarks>
		IAntRef IsClientMotion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovementStyle: 'MovementStyleType' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		MovementStyleType MovementStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MultiNavLayerStartActive: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool MultiNavLayerStartActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
