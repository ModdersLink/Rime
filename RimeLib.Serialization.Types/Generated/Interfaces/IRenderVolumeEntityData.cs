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

/// <summary>RenderVolumeEntityData, in Venice, Warsaw.</summary>
public interface IRenderVolumeEntityData : ISpatialEntityData
{
	/// <summary>In Venice, Warsaw.</summary>
	bool Enabled { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	ISurfaceShaderInstanceDataStruct Shader { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	RenderVolumeTransformType TransformType { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec4 UserMasks { get; set; }
}
