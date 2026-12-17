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

/// <summary>VisualVectorShapeData, in Venice, Warsaw.</summary>
public interface IVisualVectorShapeData : IVectorShapeData
{
	/// <summary>In Venice, Warsaw.</summary>
	uint DrawOrderIndex { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ErrorTolerance { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ISurfaceShaderBaseAsset> Shader3d { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float TessellationTriangleSize { get; set; }
}
