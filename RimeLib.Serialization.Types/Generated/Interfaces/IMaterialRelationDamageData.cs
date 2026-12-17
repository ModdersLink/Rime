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

/// <summary>MaterialRelationDamageData, in Havana, Venice, Warsaw.</summary>
public interface IMaterialRelationDamageData : IPhysicsPropertyRelationPropertyData
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AllowClientDestruction { get; set; }
	float CollisionDamageMultiplier { get; set; }
	float CollisionDamageThreshold { get; set; }
	float DamagePenetrationMultiplier { get; set; }
	float DamageProtectionMultiplier { get; set; }
	float DamageProtectionThreshold { get; set; }
	float ExplosionCoverDamageModifier { get; set; }
	bool InflictsDemolitionDamage { get; set; }
}
