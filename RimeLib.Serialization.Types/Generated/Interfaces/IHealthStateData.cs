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

/// <summary>HealthStateData, in Havana, Venice, Warsaw.</summary>
public interface IHealthStateData : IDataContainer
{
	bool CanSupportOtherParts { get; set; }
	bool CopyDamageToBanger { get; set; }
	float Health { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Indestructable { get; set; }
	RefArray<INetworkableLoosePartPhysicsData> LoosePartPhysics { get; set; }
	RefArray<IGameObjectData> Objects { get; set; }
	uint PartIndex { get; set; }
	bool PhysicsEnabled { get; set; }
	CtrRef<IObjectBlueprint> SpawnedBangerBlueprint { get; set; }
	CtrRef<IBangerSpawnImpulseParams> SpawnedBangerImpulseParams { get; set; }
}
