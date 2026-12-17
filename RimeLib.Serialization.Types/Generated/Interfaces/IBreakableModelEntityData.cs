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

/// <summary>BreakableModelEntityData, in Havana, Venice, Warsaw.</summary>
public interface IBreakableModelEntityData : IGamePhysicsEntityData
{
	uint BoneCount { get; set; }
	float DecalVolumeScaleFactor { get; set; }
	CtrRef<ISurfaceShaderBaseAsset> DecalVolumeShader { get; set; }
	CtrRef<IEdgeModelLightMapData> EdgeModelLightMapData { get; set; }
	CtrRef<IMeshAsset> Mesh { get; set; }
}
