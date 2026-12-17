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

/// <summary>GadgetSpawnerProjectileEntityData, in Havana.</summary>
public interface IGadgetSpawnerProjectileEntityData : IBulletEntityData, IGameComponentEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new byte ClientRuntimeComponentCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new byte ClientRuntimeTransformationCount { get; set; }
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new RefArray<IGameObjectData> Components { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 DestinationMeshOffset { get; set; }
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new bool Enabled { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> GadgetEntity { get; set; }
	/// <summary>In Havana.</summary>
	uint MaxDeployables { get; set; }
	/// <summary>In Havana.</summary>
	float ParabolicPathHeight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new byte ServerRuntimeComponentCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new byte ServerRuntimeTransformationCount { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 SpawnOffset { get; set; }
}
