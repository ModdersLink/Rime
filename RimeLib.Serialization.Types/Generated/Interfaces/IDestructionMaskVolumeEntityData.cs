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

/// <summary>DestructionMaskVolumeEntityData, in Venice, Warsaw.</summary>
public interface IDestructionMaskVolumeEntityData : ISpatialEntityData
{
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec4 DustAccumulationCurve { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float DustAccumulationLifeTime { get; set; }
	/// <summary>In Venice.</summary>
	bool Enabled { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Radius { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	ISurfaceShaderInstanceDataStruct Shader { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec4 ShaderUserMasks { get; set; }
}
