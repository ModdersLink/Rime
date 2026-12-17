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

/// <summary>GameTweakAIDamage, in Havana, Warsaw.</summary>
public interface IGameTweakAIDamage : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float DamageBucketSizeEnemies { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DamageBucketSizeFriendlies { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DamageBucketSizeHumanSquad { get; set; }
	/// <summary>In Havana.</summary>
	float DamageFriendlyKillRange { get; set; }
	/// <summary>In Havana.</summary>
	float DamageToHumanModifier { get; set; }
}
