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
	/// QueryFilterEntityData, declared in Casablanca, Contact, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IQueryFilterEntityData :
		IEntityData,
		IGameplayQueryBaseEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Contact, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Incom, Kingston, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Contact, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputData: 'QueryFilterEntityInputData' in Casablanca, Contact, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Contact, Tunguska, Whiteshark, none in Glacier, Kingston.<br/>
		/// Default: { TargetOffset: { x: 0.0, y: 0.0, z: 0.0 }, FilterOutDistanceType: 1, FilterOutDistance: -1.0, FilterOutAngle: -1.0, FilterOutXZAngle: -1.0, HeightDifference: -1.0, MinTargetAngleFromForwardDirection: 0.0, MaxTargetAngleFromForwardDirection: 180.0, MaxResults: -1, DistanceSortingWeight: 1.0, AngleSortingWeight: 1.0, SortOutputMode: 5, FilterOutFriendly: false, FilterOutEnemies: false, FilterOutSpecificControllable: true, FilterOutAllButSquad: false, SelectOnlyFirstMatching: false, FilterClearLineOfSight: false, IgnoreCharactersForLos: false, IgnoreSeeThroughMaterial: false, IgnorePenetrableMaterial: false, UseEyePositionForLos: false, PoseFilter: { FilterOutStandPose: false, FilterOutCrouchPose: false, FilterOutPronePose: false }, FilterOutDeadControllables: true, FilterOutShieldedCharacters: false } in Casablanca, { FilterOutDistance: -1.0, FilterOutAngle: -1.0, FilterOutFriently: false, FilterOutEnemies: false, FilterOutSpecificControllable: true, SelectOnlyFirstMatching: false, FilterClearLineOfSight: false, FilterOutDeadControllables: true } in Contact, { TargetOffset: { X: 0.0, Y: 0.0, Z: 0.0 }, FilterOutCharacterAbilitiesId: null, FilterOutMaterials: null, FilterOutDiceEntityCategories: null, FilterOutAngle: -1.0, FilterOutDistance: -1.0, SortOutputMode: 0, HeightDifference: -1.0, AngleSortingWeight: 1.0, FilterOutDistanceType: 1, FilterOutXZAngle: -1.0, MaxResults: -1, MinTargetAngleFromForwardDirection: 0.0, MaxTargetAngleFromForwardDirection: 180.0, DistanceSortingWeight: 1.0, MaxLateralDistance: 0.0, PoseFilter: { FilterOutPronePose: false, FilterOutStandPose: false, FilterOutCrouchPose: false }, UseMaxLateralDistance: false, FilterOutAllButSquad: false, IgnoreCharactersForLos: false, UsePlayerPrimaryControllable: false, FilterOutSpecificControllable: true, FilterClearLineOfSight: false, FilterOutShieldedCharacters: false, FilterOutDeadControllables: true, FilterOutFriendly: false, SelectOnlyFirstMatching: false, IgnorePenetrableMaterial: false, IgnoreSeeThroughMaterial: false, FilterOutEnemies: false, UseEyePositionForLos: false, FilterOutNeutral: false } in Glacier, { TargetOffset: { x: 0.0, y: 0.0, z: 0.0 }, DebugDrawColor: { x: 1.0, y: 0.0, z: 0.0, w: 0.5 }, FilterOutDistanceType: 1, FilterOutDistance: -1.0, FilterOutAngle: -1.0, DistanceMultiplier: 1.0, AngleMultiplier: 1.0, MinTargetAngleFromForwardDirection: 0.0, MaxTargetAngleFromForwardDirection: 180.0, LowerMaxHeightDifference: 0.0, UpperMaxHeightDifference: 0.0, MaxResults: -1, SortOutputMode: 0, DebugLifeTime: 0.0, UseLowerMaxHeightDifference: false, UseUpperMaxHeightDifference: false, SortOutputLeftToRight: false, FilterOutFriently: false, FilterOutEnemies: false, FilterOutShielded: false, FilterOutSpecificControllable: true, SelectOnlyFirstMatching: false, FilterOutDeadControllables: true, FilterClearLineOfSight: false, IgnoreCharactersForLos: false, IgnoreSeeThroughMaterial: false, IgnorePenetrableMaterial: false, DebugQuery: false } in Incom, { TargetOffset: { X: 0.0, Y: 0.0, Z: 0.0 }, FilterOutMaterials: null, FilterOutCharacterAbilitiesId: null, FilterOutDiceEntityCategories: null, FilterOutDistanceType: 1, FilterOutXZAngle: -1.0, HeightDifference: -1.0, FilterOutAngle: -1.0, MaxResults: -1, MinTargetAngleFromForwardDirection: 0.0, FilterOutDistance: -1.0, SortOutputMode: 5, MaxLateralDistance: 0.0, DistanceSortingWeight: 1.0, MaxTargetAngleFromForwardDirection: 180.0, AngleSortingWeight: 1.0, PoseFilter: { FilterOutPronePose: false, FilterOutStandPose: false, FilterOutCrouchPose: false }, FilterOutShieldedCharacters: false, FilterOutNeutral: false, FilterOutEnemies: false, FilterClearLineOfSight: false, IgnoreSeeThroughMaterial: false, FilterOutDeadControllables: true, SelectOnlyFirstMatching: false, FilterOutAllButSquad: false, IgnorePenetrableMaterial: false, IgnoreCharactersForLos: false, FilterOutFriendly: false, UsePlayerPrimaryControllable: false, FilterOutSpecificControllable: true, UseEyePositionForLos: false, UseMaxLateralDistance: false } in Kingston, { TargetOffset: { x: 0.0, y: 0.0, z: 0.0 }, FilterOutDistanceType: 1, FilterOutDistance: -1.0, FilterOutAngle: -1.0, FilterOutXZAngle: -1.0, HeightDifference: -1.0, DistanceMultiplier: 1.0, AngleMultiplier: 1.0, MinTargetAngleFromForwardDirection: 0.0, MaxTargetAngleFromForwardDirection: 180.0, MaxResults: -1, SortOutputMode: 0, FilterOutFriently: false, FilterOutEnemies: false, FilterOutSpecificControllable: true, FilterOutAllButSquad: false, SelectOnlyFirstMatching: false, FilterClearLineOfSight: false, IgnoreCharactersForLos: false, IgnoreSeeThroughMaterial: false, PoseFilter: { FilterOutStandPose: false, FilterOutCrouchPose: false, FilterOutPronePose: false }, IgnorePenetrableMaterial: false, FilterOutDeadControllables: true, FilterOutShieldedCharacters: false } in Tunguska, { TargetOffset: { x: 0.0, y: 0.0, z: 0.0 }, DebugDrawColor: { x: 1.0, y: 0.0, z: 0.0, w: 0.5 }, FilterOutDistanceType: 1, FilterOutDistance: -1.0, FilterOutAngle: -1.0, FilterOutTargetFacingAngle: -1.0, DistanceMultiplier: 1.0, AngleMultiplier: 1.0, MinTargetAngleFromForwardDirection: 0.0, MaxTargetAngleFromForwardDirection: 180.0, LowerMaxHeightDifference: 0.0, UpperMaxHeightDifference: 0.0, MaxLateralDistance: 0.0, MaxResults: -1, SortOutputMode: 0, DebugLifeTime: 0.0, UseLowerMaxHeightDifference: false, UseUpperMaxHeightDifference: false, UseMaxLateralDistance: false, SortOutputLeftToRight: false, FilterOutFriently: false, FilterOutEnemies: false, FilterOutShielded: true, FilterOutSpecificControllable: true, SelectOnlyFirstMatching: false, FilterOutDeadControllables: true, FilterClearLineOfSight: false, IgnoreCharactersForLos: false, IgnoreSeeThroughMaterial: false, IgnorePenetrableMaterial: false, UseDetailedGameWorldForLos: false, DebugQuery: false } in Walrus, { TargetOffset: { x: 0.0, y: 0.0, z: 0.0 }, FilterOutDistance: -1.0, FilterOutAngle: -1.0, DistanceMultiplier: 1.0, AngleMultiplier: 1.0, MinTargetAngleFromForwardDirection: 0.0, MaxTargetAngleFromForwardDirection: 180.0, MaxResults: -1, TargetHeightFactor: 0.5, SortOutputLeftToRight: false, FilterOutFriently: false, FilterOutEnemies: false, FilterOutShielded: false, FilterOutEmptyControllables: false, FilterOutSpecificControllable: true, SelectOnlyFirstMatching: false, FilterClearLineOfSight: false, IgnoreCharactersForLos: false, IgnoreSeeThroughMaterial: false, IgnorePenetrableMaterial: false, FilterOutDeadControllables: true } in Whiteshark.<br/>
		/// </remarks>
		IQueryFilterEntityInputData InputData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartTransform: 'LinearTransform' in Casablanca, Contact, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, Incom, Kingston, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Contact, Incom, Tunguska, Walrus, Whiteshark, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier, Kingston.<br/>
		/// </remarks>
		ILinearTransform StartTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartPositionOffset: 'Vec3' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 StartPositionOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Input: 'QueryEntityResult' in Casablanca, Contact, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Contact, Glacier, Kingston, Tunguska, Whiteshark.<br/>
		/// Default: { QueryEntityResultUniquID: 0, Unused: 0 } in Casablanca, Incom, Walrus, { PointerCastToInt: 0 } in Contact, Tunguska, Whiteshark, { QueryEntityResultUniquID: 0, unused: 0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IQueryEntityResult Input
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Latency: 'Float32' in Casablanca, Contact, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Incom, Kingston, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Contact, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float Latency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamId: 'TeamId' in Casablanca, Contact, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Incom, Kingston, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Contact, Glacier, Incom, Kingston, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		TeamId TeamId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadId: 'SquadId' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		SquadId SquadId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseTransformFromOwnControllable: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool UseTransformFromOwnControllable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseAimTransformFromOwnControllable: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool UseAimTransformFromOwnControllable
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
