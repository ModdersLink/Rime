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

/// <summary>DamageAndPrecisionData, in Havana, Warsaw.</summary>
public interface IDamageAndPrecisionData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float AiDamageBucketTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float BulletDamage { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsSquadUsingDamageBucket { get; set; }
}
