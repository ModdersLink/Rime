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

/// <summary>ScoringData, in Havana, Venice, Warsaw.</summary>
public interface IScoringData : IAsset
{
	RefArray<IScoringBucketData> Buckets { get; set; }
	RefArray<IScoringHandlerData> ScoringHandlers { get; set; }
	RefArray<IScoringTypeData> ScoringTypes { get; set; }
}
