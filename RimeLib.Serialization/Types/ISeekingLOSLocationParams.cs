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
	/// SeekingLOSLocationParams, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface ISeekingLOSLocationParams :
		IGameDataContainer
	{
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
		/// RequiredMinMoveDistance: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 2.0 in Morrison.<br/>
		/// </remarks>
		float RequiredMinMoveDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomScoreMax: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 20.0 in Morrison.<br/>
		/// </remarks>
		float RandomScoreMax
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
