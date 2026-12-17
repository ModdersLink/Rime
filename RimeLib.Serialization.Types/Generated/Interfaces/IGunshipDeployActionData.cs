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

/// <summary>GunshipDeployActionData, in Warsaw.</summary>
public interface IGunshipDeployActionData : ICommanderActionBaseData
{
	/// <summary>In Warsaw.</summary>
	float DamageFromEnemyOwnershipFrequency { get; set; }
	/// <summary>In Warsaw.</summary>
	float DamageFromEnemyOwnershipPerSecond { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IPrefabBlueprint> GunshipPrefabBlueprint { get; set; }
}
