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
	/// MoveToLOSLocationParams, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IMoveToLOSLocationParams :
		IGameDataContainer
	{
		/// <remarks>
		/// NearbyAnchorTagScore: 'NearbyAnchorTagLocationRatingParam' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { AnchorTag: 0, IdealRange: 5.0, MaxScore: 100.0, MaxRange: 40.0 } in Morrison.<br/>
		/// </remarks>
		INearbyAnchorTagLocationRatingParam NearbyAnchorTagScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomRequirements: 'BoolProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IBoolProvider? CustomRequirements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EngagementRangeScore: 'EngagementRangeLocationRatingParam' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { ScoreAtShortRange: 20.0, ScoreOutsideLongRange: 0.0, ScoreAtLongRange: 20.0, ScoreAtMelee: 0.0, ScoreAtMediumRange: 100.0, ScoreWithinMelee: 0.0 } in Morrison.<br/>
		/// </remarks>
		IEngagementRangeLocationRatingParam EngagementRangeScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightAdvantageScore: 'HeightAdvantageLocationRatingParam' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { IdealAngle: 50.0, MaxScore: 50.0, MinScore: 20.0, MinAngle: 30.0, MinDistance: 10.0, MaxAngle: 70.0 } in Morrison.<br/>
		/// </remarks>
		IHeightAdvantageLocationRatingParam HeightAdvantageScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NearbyAllyPenalty: 'NearbyAllyPenaltyLocationRatingParam' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { MaxPenalty: 20.0, PenaltyPerAlly: 4.0, SphereRadius: 5.0 } in Morrison.<br/>
		/// </remarks>
		INearbyAllyPenaltyLocationRatingParam NearbyAllyPenalty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NearbyHostilityPenalty: 'NearbyHostilityPenaltyLocationRatingParam' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { MaxPenalty: 100.0, MaxRange: 40.0, MinRange: 5.0 } in Morrison.<br/>
		/// </remarks>
		INearbyHostilityPenaltyLocationRatingParam NearbyHostilityPenalty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceToLocationScore: 'DistanceToPositionLocationRatingParam' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { MaxScore: 100.0, MaxRange: 40.0, IdealRange: 5.0 } in Morrison.<br/>
		/// </remarks>
		IDistanceToPositionLocationRatingParam DistanceToLocationScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxNearbyCreatureRequirement: 'MaxNearbyCreatureLocationRequirement' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { MaxCreaturesAllowed: 5, SphereRadius: 3.0 } in Morrison.<br/>
		/// </remarks>
		IMaxNearbyCreatureLocationRequirement MaxNearbyCreatureRequirement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoftLeashScore: 'SoftLeashLocationRatingParam' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { WithinSoftLeashScore: 100.0 } in Morrison.<br/>
		/// </remarks>
		ISoftLeashLocationRatingParam SoftLeashScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseHeightAdvantage: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool UseHeightAdvantage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
