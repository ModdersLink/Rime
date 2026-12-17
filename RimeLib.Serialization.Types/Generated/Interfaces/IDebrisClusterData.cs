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

/// <summary>DebrisClusterData, in Havana, Venice, Warsaw.</summary>
public interface IDebrisClusterData : ISpatialEntityData
{
	bool ActivateOnSpawn { get; set; }
	CtrRef<IEffectBlueprint> ActivationEffect { get; set; }
	float ActivationPushForceMul { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte ClientRuntimeComponentCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte ClientRuntimeTransformationCount { get; set; }
	bool ClientSideOnly { get; set; }
	/// <summary>In Venice.</summary>
	float ClusterLifetime { get; set; }
	RefArray<IGameObjectData> Components { get; set; }
	uint CompositePartCount { get; set; }
	bool DeactivatePartsOnSleep { get; set; }
	CtrRef<IEffectBlueprint> Effect { get; set; }
	bool Enabled { get; set; }
	CtrRef<ISpatialEntityData> Explosion { get; set; }
	bool InEffectWorldOnly { get; set; }
	Vec3 InitRotationRndMul { get; set; }
	bool KillPartsOnCollision { get; set; }
	uint MaxActivePartsCount { get; set; }
	CtrRef<IMeshAsset> Mesh { get; set; }
	bool NoCollision { get; set; }
	/// <summary>In Havana.</summary>
	bool NoCollisionGen3 { get; set; }
	bool OnPartCollisionEnable { get; set; }
	float OnPartCollisionSpeedThreshold { get; set; }
	List<IDebrisClusterPartInfoData> PartHierarchy { get; set; }
	bool PartialDestruction { get; set; }
	CtrRef<IPhysicsEntityData> PhysicsData { get; set; }
	float ProjectileForceTransferMul { get; set; }
	Vec3 PushVelocityMul { get; set; }
	Vec3 PushVelocityRndMul { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RuntimeClusterLifetime { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte ServerRuntimeComponentCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte ServerRuntimeTransformationCount { get; set; }
	bool SpawnExplosionOnFirstImpactOnly { get; set; }
}
