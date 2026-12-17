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

/// <summary>BoneCollisionComponentData, in Havana, Venice, Warsaw.</summary>
public interface IBoneCollisionComponentData : IComponentData
{
	/// <summary>In Havana.</summary>
	int CollisionIndex { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ISkeletonCollisionData> SkeletonCollisionData { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> SkeletonCollisionDataList { get; set; }
}
