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

/// <summary>VegetationBaseEntityData, in Havana, Venice, Warsaw.</summary>
public interface IVegetationBaseEntityData : ISpatialEntityData
{
	List<LinearTransform> BasePoseTransforms { get; set; }
	/// <summary>In Venice.</summary>
	List<Vec3> BasePoseTranslations { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<bool> BoneIsStem { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte ClientRuntimeComponentCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte ClientRuntimeTransformationCount { get; set; }
	RefArray<IGameObjectData> Components { get; set; }
	bool Enabled { get; set; }
	List<int> Hierarchy { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<LinearTransform> LowResBasePoseTransforms { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<int> LowResHierarchy { get; set; }
	CtrRef<ISkinnedMeshAsset> Mesh { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<int> PartHierarchy { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<int> PartIndirection { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<float> PartInitialHealths { get; set; }
	CtrRef<IPhysicsEntityData> PhysicsData { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte ServerRuntimeComponentCount { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte ServerRuntimeTransformationCount { get; set; }
	CtrRef<ISkinnedMeshAsset> ShadowMesh { get; set; }
}
