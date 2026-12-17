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

/// <summary>ScoringBucketModifierData, in Havana, Warsaw.</summary>
public interface IScoringBucketModifierData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	ScoringBucket Bucket { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Modifier { get; set; }
}
