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

/// <summary>MeshComponentData, in Havana, Venice, Warsaw.</summary>
public interface IMeshComponentData : IComponentData
{
	RefArray<IBoneFakePhysicsData> BoneFakePhysics { get; set; }
	CtrRef<IMeshAsset> Mesh { get; set; }
	CtrRef<ISkeletonAsset> Skeleton { get; set; }
}
