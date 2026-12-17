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

/// <summary>AttachedModelPhysicsComponentData, in Havana.</summary>
public interface IAttachedModelPhysicsComponentData : IStaticModelPhysicsComponentData
{
	/// <summary>In Havana.</summary>
	bool AlwaysAllowFriendlyFire { get; set; }
	/// <summary>In Havana.</summary>
	bool AwardPointsOnEntityDestroyed { get; set; }
	/// <summary>In Havana.</summary>
	float DotProductValue { get; set; }
	/// <summary>In Havana.</summary>
	bool DynamicSpatialObject { get; set; }
	/// <summary>In Havana.</summary>
	float ScoringCooldown { get; set; }
	/// <summary>In Havana.</summary>
	float SphereCastRadius { get; set; }
}
