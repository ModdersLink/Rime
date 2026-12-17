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

/// <summary>ScoringBucketData, in Havana, Venice, Warsaw.</summary>
public interface IScoringBucketData : IDataContainer
{
	bool AddToEntry { get; set; }
	ScoringBucketType BucketType { get; set; }
	RefArray<IStatsCategoryBaseData> ConnectedCategories { get; set; }
	ScoringBucket DestinationBucket { get; set; }
	bool GlobalScore { get; set; }
	/// <summary>In Havana.</summary>
	bool HideInEOR { get; set; }
	string Name { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IScoringBucketData> RankBucket { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string RawName { get; set; }
	bool RoundScore { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IScoringBucketData> TeamTotalBucket { get; set; }
	List<IScoringBucketUnlockData> Unlocks { get; set; }
}
