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

/// <summary>SubSkeleton, in Havana, Venice, Warsaw.</summary>
public interface ISubSkeleton : IEbxSerializable
{
	List<int> BoneMap { get; set; }
	CtrRef<ISkeletonAsset> Skeleton { get; set; }
	List<LinearTransform> TransformMap { get; set; }
}
