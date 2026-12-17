///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>CoverQueryData, in Havana, Warsaw.</summary>
public interface ICoverQueryData : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	float DefaultPathfindingThreshold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<float> DistanceToTarget { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool EnableZeroCoverWarning { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float LineOfFireScore { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxRejectedTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxTargetDistanceForRejectedByLineOfFire { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int MinCountForSecondaryFilter { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float NavigationScore { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PathfindingLowerLimit { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PathfindingScore { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<float> PathfindingThresholds { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<ICoverQueryScoreRuntime> RuntimeScores { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<ICoverQueryScoreBase> Scores { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ICoverQuerySpatialBase> SecondarySpatialFilter { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ICoverQuerySpatialBase> SpatialFilter { get; set; }
}
