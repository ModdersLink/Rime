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
	/// MovementBehaviorMoveToTarget, declared in Contact, DAI, Morrison, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Morrison, PVZGW2, PVZGW3.<br/>
	/// Default of MovementBehavior.Name: "Move To Target" in PVZGW2.<br/>
	/// </remarks>
	public interface IMovementBehaviorMoveToTarget :
		IMETargetedMovementBehavior,
		IMovementBehavior,
		IDylanMovementBehavior,
		IPVZMovementBehavior
	{
		/// <summary>
		/// The type of MovementBehaviorMoveToTarget.StopThreshold, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatProvider?: 'FloatProvider' from Contact, Morrison.<br/>
		/// float: 'Float32' from DAI, PVZGW2.<br/>
		/// </remarks>
		public union StopThresholdUnion(IFloatProvider?, float);

		/// <remarks>
		/// StopThreshold: 'FloatProvider' in Contact, Morrison, 'Float32' in DAI, PVZGW2.<br/>
		/// Flags: none in Contact, Morrison, Blittable | LayoutImmutable in DAI, PVZGW2.<br/>
		/// Default: 1.5 in DAI, 0.5 in PVZGW2.<br/>
		/// </remarks>
		StopThresholdUnion StopThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdatePeriod: 'Float32' in Contact, DAI, Morrison, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Morrison, PVZGW2.<br/>
		/// Default: 0.33 in Contact, DAI, Morrison, 0.66 in PVZGW2.<br/>
		/// </remarks>
		float UpdatePeriod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OrientationType: 'MovementBehaviorOrientationType' in Contact, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, PVZGW2.<br/>
		/// Default: 0 in Contact, PVZGW2.<br/>
		/// </remarks>
		new MovementBehaviorOrientationType OrientationType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YTolerance: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1.5 in Contact.<br/>
		/// </remarks>
		float YTolerance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateDistance: 'Float32' in Contact, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, PVZGW2, PVZGW3.<br/>
		/// Default: 2.5 in Contact, 1.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float UpdateDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StopAtGoal: 'Boolean' in Contact, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, PVZGW2.<br/>
		/// Default: true in Contact, false in PVZGW2.<br/>
		/// </remarks>
		bool StopAtGoal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiresLineOfSight: 'Boolean' in Contact, DAI, Morrison, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Morrison, PVZGW2.<br/>
		/// Default: true in Contact, DAI, Morrison, PVZGW2.<br/>
		/// </remarks>
		bool RequiresLineOfSight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Target: 'TacticsTarget' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		new TacticsTarget Target
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Offset: 'Vec3' in DAI.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in DAI.<br/>
		/// </remarks>
		IVec3 Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LOSTestHeight: 'FloatProvider' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IFloatProvider? LOSTestHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSelfAttackRadius: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: true in DAI.<br/>
		/// </remarks>
		bool UseSelfAttackRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseTargetAttackRadius: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool UseTargetAttackRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OffsetIsCameraRelative: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool OffsetIsCameraRelative
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StopMode: 'PathfinderGoalStopMode' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		PathfinderGoalStopMode StopMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeCharacterRadius: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool IncludeCharacterRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateTime: 'Float32' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 2.0 in PVZGW2.<br/>
		/// </remarks>
		float UpdateTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalMoverTune: 'MoverTuneOverride' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IMoverTuneOverride? AdditionalMoverTune
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionBehindTargetFilter: 'AITypeFilterWrapper' in PVZGW2.<br/>
		/// Flags: Blittable in PVZGW2.<br/>
		/// Default: { Filter: -1 } in PVZGW2.<br/>
		/// </remarks>
		IAITypeFilterWrapper PositionBehindTargetFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StopFiring: 'Boolean' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: false in PVZGW2.<br/>
		/// </remarks>
		new bool StopFiring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateTargetPosition: 'Boolean' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: true in PVZGW2.<br/>
		/// </remarks>
		bool UpdateTargetPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionBehindTargetDistance: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -1.0 in PVZGW3.<br/>
		/// </remarks>
		float PositionBehindTargetDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetType: 'AiTargetBehaviorType' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1 in PVZGW3.<br/>
		/// </remarks>
		AiTargetBehaviorType TargetType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetTypeData: 'Int32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -1 in PVZGW3.<br/>
		/// </remarks>
		int TargetTypeData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveToIntersection: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool MoveToIntersection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
