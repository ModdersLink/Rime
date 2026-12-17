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

/// <summary>MeshMaterial, in Havana, Venice, Warsaw.</summary>
public interface IMeshMaterial : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	float BackFaceCullEpsilon { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DisplacementBias { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ITextureAsset> DisplacementMap { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint DisplacementMapTexCoord { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DisplacementScale { get; set; }
	/// <summary>In Havana.</summary>
	uint ManualDrawOrderPriority { get; set; }
	ISurfaceShaderInstanceDataStruct Shader { get; set; }
	CtrRef<ISurfaceShaderInstanceData> ShaderInstance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ShapeFactor { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool SmoothEdgeVertices { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TessellationMaxDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TessellationTriangleSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ShaderTessellationType TessellationType { get; set; }
}
