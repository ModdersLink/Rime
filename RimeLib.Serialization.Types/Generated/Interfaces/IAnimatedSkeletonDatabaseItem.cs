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

/// <summary>AnimatedSkeletonDatabaseItem, in Venice.</summary>
public interface IAnimatedSkeletonDatabaseItem : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	CtrRef<ISkeletonAsset> Asset { get; set; }
	/// <summary>In Venice.</summary>
	string HeadBone { get; set; }
	/// <summary>In Venice.</summary>
	string HipBone { get; set; }
	/// <summary>In Venice.</summary>
	List<int> Names { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IRagdollAsset> Ragdoll { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISkeletonCollisionData> RagdollCollision { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISkeletonCollisionData> SoldierCollision { get; set; }
	/// <summary>In Venice.</summary>
	List<string> SpecialBones { get; set; }
}
