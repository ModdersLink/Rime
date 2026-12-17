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

/// <summary>StaticModelEntityData, in Havana, Venice, Warsaw.</summary>
public interface IStaticModelEntityData : IGamePhysicsEntityData
{
	/// <summary>In Havana.</summary>
	bool AllowAttachingProjectiles { get; set; }
	/// <summary>In Havana.</summary>
	bool AllowGrapple { get; set; }
	bool AnimatePhysics { get; set; }
	List<LinearTransform> BasePoseTransforms { get; set; }
	uint BoneCount { get; set; }
	/// <summary>In Havana.</summary>
	LinearTransform ClientTransform { get; set; }
	/// <summary>In Havana.</summary>
	bool DeleteObjectForCinematics { get; set; }
	bool ExcludeFromNearbyObjectDestruction { get; set; }
	CtrRef<IMeshAsset> Mesh { get; set; }
	IStaticModelNetworkInfo NetworkInfo { get; set; }
	RefArray<IPartLinkData> PartLinks { get; set; }
	List<IPhysicsPartInfo> PhysicsPartInfos { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool TerrainShaderNodesEnable { get; set; }
	bool Visible { get; set; }
}
