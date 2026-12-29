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
	/// DynamicQueryFilterEntityData, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// </remarks>
	public interface IDynamicQueryFilterEntityData :
		IGameplayQueryBaseEntityData,
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0 in Incom, Walrus.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputData: 'QueryFilterEntityInputData' in Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { TargetOffset: { x: 0.0, y: 0.0, z: 0.0 }, DebugDrawColor: { x: 1.0, y: 0.0, z: 0.0, w: 0.5 }, FilterOutDistanceType: 1, FilterOutDistance: -1.0, FilterOutAngle: -1.0, DistanceMultiplier: 1.0, AngleMultiplier: 1.0, MinTargetAngleFromForwardDirection: 0.0, MaxTargetAngleFromForwardDirection: 180.0, LowerMaxHeightDifference: 0.0, UpperMaxHeightDifference: 0.0, MaxResults: -1, SortOutputMode: 0, DebugLifeTime: 0.0, UseLowerMaxHeightDifference: false, UseUpperMaxHeightDifference: false, SortOutputLeftToRight: false, FilterOutFriently: false, FilterOutEnemies: false, FilterOutShielded: false, FilterOutSpecificControllable: true, SelectOnlyFirstMatching: false, FilterOutDeadControllables: true, FilterClearLineOfSight: false, IgnoreCharactersForLos: false, IgnoreSeeThroughMaterial: false, IgnorePenetrableMaterial: false, DebugQuery: false } in Incom, { TargetOffset: { x: 0.0, y: 0.0, z: 0.0 }, DebugDrawColor: { x: 1.0, y: 0.0, z: 0.0, w: 0.5 }, FilterOutDistanceType: 1, FilterOutDistance: -1.0, FilterOutAngle: -1.0, FilterOutTargetFacingAngle: -1.0, DistanceMultiplier: 1.0, AngleMultiplier: 1.0, MinTargetAngleFromForwardDirection: 0.0, MaxTargetAngleFromForwardDirection: 180.0, LowerMaxHeightDifference: 0.0, UpperMaxHeightDifference: 0.0, MaxLateralDistance: 0.0, MaxResults: -1, SortOutputMode: 0, DebugLifeTime: 0.0, UseLowerMaxHeightDifference: false, UseUpperMaxHeightDifference: false, UseMaxLateralDistance: false, SortOutputLeftToRight: false, FilterOutFriently: false, FilterOutEnemies: false, FilterOutShielded: true, FilterOutSpecificControllable: true, SelectOnlyFirstMatching: false, FilterOutDeadControllables: true, FilterClearLineOfSight: false, IgnoreCharactersForLos: false, IgnoreSeeThroughMaterial: false, IgnorePenetrableMaterial: false, UseDetailedGameWorldForLos: false, DebugQuery: false } in Walrus.<br/>
		/// </remarks>
		IQueryFilterEntityInputData InputData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartTransform: 'LinearTransform' in Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Incom, Walrus.<br/>
		/// </remarks>
		ILinearTransform StartTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Input: 'QueryEntityResult' in Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Incom, Walrus.<br/>
		/// Default: { QueryEntityResultUniquID: 0, Unused: 0 } in Incom, Walrus.<br/>
		/// </remarks>
		IQueryEntityResult Input
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Filters: 'QueryFilter[]' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IList<IQueryFilter?> Filters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Latency: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0.0 in Incom, Walrus.<br/>
		/// </remarks>
		float Latency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamId: 'TeamId' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 0 in Incom, Walrus.<br/>
		/// </remarks>
		TeamId TeamId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LineOfSightStartTransform: 'LinearTransform' in Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Walrus.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Walrus.<br/>
		/// </remarks>
		ILinearTransform LineOfSightStartTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
