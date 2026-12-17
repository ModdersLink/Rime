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

/// <summary>GameTweakBucketDamage, in Havana, Warsaw.</summary>
public interface IGameTweakBucketDamage : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	IEvasiveBucketTimeSettings EvasiveBucketTimeSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<float> PlayerDamageBucketTimes { get; set; }
}
