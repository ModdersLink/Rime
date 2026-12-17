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

/// <summary>TerrainQuadDecalData, in Venice, Warsaw.</summary>
public interface ITerrainQuadDecalData : IVisualVectorShapeData
{
	/// <summary>In Venice, Warsaw.</summary>
	ITerrainQuadDecalAtlasTile AtlasTile { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ITerrainQuadDecalAtlasTileTemplateData> AtlasTileTemplate { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ISurfaceShaderBaseAsset> Shader2d { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<ISurfaceShaderBaseAsset> Shader2dMeshScatteringMask { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ISurfaceShaderBaseAsset> Shader3dZOnly { get; set; }
	/// <summary>In Warsaw.</summary>
	bool TangentSpaceEnable { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec4 UserMasks { get; set; }
}
