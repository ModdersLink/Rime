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
	/// OldCoverQueryData, declared in Casablanca, Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Walrus.<br/>
	/// </remarks>
	public interface IOldCoverQueryData :
		IAsset
	{
		/// <remarks>
		/// LineOfFireScore: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 0.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float LineOfFireScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTargetDistanceForRejectedByLineOfFire: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 3.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float MaxTargetDistanceForRejectedByLineOfFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NavigationScore: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 0.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float NavigationScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PathfindingScore: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 0.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float PathfindingScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceToTarget: 'Float32[]' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IList<float> DistanceToTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PathfindingThresholds: 'Float32[]' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IList<float> PathfindingThresholds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultPathfindingThreshold: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 1.5 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float DefaultPathfindingThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PathfindingLowerLimit: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 10.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float PathfindingLowerLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PathfindingUpperLimit: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 0.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float PathfindingUpperLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoverQueryPathEnemyAvoidance: 'CoverQueryPathEnemyAvoidanceData' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus.<br/>
		/// Default: { AvoidHumans: { AvoidanceType: 0, AvoidanceInnerRadius: 0.0, AvoidanceOuterRadius: 6.0, AvoidanceHeight: 2.0, LookAheadDistance: -1.0, Enabled: false, CheckNavRaycast: true }, AvoidAI: { AvoidanceType: 0, AvoidanceInnerRadius: 0.0, AvoidanceOuterRadius: 6.0, AvoidanceHeight: 2.0, LookAheadDistance: -1.0, Enabled: false, CheckNavRaycast: true }, InnerZoneScore: 0.0, OuterZoneScore: 0.0, NotPassingAvoidanceAreaScore: 0.0 } in Casablanca, { AvoidHumans: { AvoidanceType: 0, AvoidanceInnerRadius: 0.0, AvoidanceOuterRadius: 6.0, AvoidanceHeight: 2.0, LookAheadDistance: -1.0, Enabled: true, CheckNavRaycast: true }, AvoidAI: { AvoidanceType: 0, AvoidanceInnerRadius: 0.0, AvoidanceOuterRadius: 6.0, AvoidanceHeight: 2.0, LookAheadDistance: -1.0, Enabled: true, CheckNavRaycast: true }, InnerZoneScore: 0.0, OuterZoneScore: 0.0, NotPassingAvoidanceAreaScore: 0.0 } in Incom, Walrus.<br/>
		/// </remarks>
		ICoverQueryPathEnemyAvoidanceData CoverQueryPathEnemyAvoidance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxRejectedTime: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 15.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float MaxRejectedTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinCountForSecondaryFilter: 'Int32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 5 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		int MinCountForSecondaryFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpatialFilter: 'CoverQuerySpatialBase' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		ICoverQuerySpatialBase? SpatialFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondarySpatialFilter: 'CoverQuerySpatialBase' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		ICoverQuerySpatialBase? SecondarySpatialFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Scores: 'CoverQueryScoreBase[]' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IList<ICoverQueryScoreBase?> Scores
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RuntimeScores: 'CoverQueryScoreRuntime[]' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IList<ICoverQueryScoreRuntime> RuntimeScores
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RejectInvalidPaths: 'Boolean' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		bool RejectInvalidPaths
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RejectUnreachableCovers: 'Boolean' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		bool RejectUnreachableCovers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
