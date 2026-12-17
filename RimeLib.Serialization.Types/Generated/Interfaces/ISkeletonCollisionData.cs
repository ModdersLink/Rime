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

/// <summary>SkeletonCollisionData, in Havana, Venice, Warsaw.</summary>
public interface ISkeletonCollisionData : IDataContainer
{
	List<IBoneCollisionData> BoneCollisionData { get; set; }
	CtrRef<ISkeletonAsset> SkeletonAsset { get; set; }
}
