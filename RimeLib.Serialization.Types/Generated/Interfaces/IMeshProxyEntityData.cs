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

/// <summary>MeshProxyEntityData, in Havana, Venice, Warsaw.</summary>
public interface IMeshProxyEntityData : ISpatialEntityData
{
	List<LinearTransform> BasePoseTransforms { get; set; }
	CtrRef<IMeshAsset> Mesh { get; set; }
}
