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

/// <summary>BFAIProjectileComponentData, in Havana, Warsaw.</summary>
public interface IBFAIProjectileComponentData : IGameComponentData
{
	/// <summary>In Havana, Warsaw.</summary>
	IBFAIProjectileBinding ProjectileGamestates { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	LinearTransform ProjectileSpawnTransform { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IBFAIProjectile> Projectiles { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 TargetPosition { get; set; }
}
