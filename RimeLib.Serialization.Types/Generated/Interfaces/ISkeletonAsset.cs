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

/// <summary>SkeletonAsset, in Havana, Venice, Warsaw.</summary>
public interface ISkeletonAsset : IBaseSkeletonAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	List<uint> BoneNameHashes { get; set; }
	List<string> BoneNames { get; set; }
	/// <summary>In Venice.</summary>
	string CameraBoneName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<int> GameplayBonesToServerSkeleton { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<int> GameplayBonesToSkeleton { get; set; }
	/// <summary>In Venice.</summary>
	string HeadBoneName { get; set; }
	List<int> Hierarchy { get; set; }
	/// <summary>In Venice.</summary>
	string HipBoneName { get; set; }
	List<LinearTransform> LocalPose { get; set; }
	List<LinearTransform> ModelPose { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<int> ServerHierarchy { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<int> ServerSkeletonToSkeletonMap { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<int> SkeletonToServerSkeletonMap { get; set; }
	/// <summary>In Venice.</summary>
	string WeaponBoneName { get; set; }
}
