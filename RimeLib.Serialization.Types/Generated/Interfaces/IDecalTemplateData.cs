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

/// <summary>DecalTemplateData, in Havana, Venice, Warsaw.</summary>
public interface IDecalTemplateData : IAsset
{
	IDecalAtlasTile AtlasTile { get; set; }
	float ClipAngle { get; set; }
	/// <summary>In Venice.</summary>
	sbyte MaterialIndex { get; set; }
	/// <summary>In Havana.</summary>
	int MaxTriangles { get; set; }
	int MeshUVIndex { get; set; }
	float NormalOffset { get; set; }
	/// <summary>In Havana.</summary>
	bool OffscreenEnabled { get; set; }
	/// <summary>In Havana.</summary>
	float OffscreenMinimumSize { get; set; }
	/// <summary>In Havana.</summary>
	ISurfaceShaderInstanceDataStruct OffscreenShader { get; set; }
	bool ProjectMultiple { get; set; }
	/// <summary>In Havana.</summary>
	bool ProjectMultipleOnBangers { get; set; }
	bool Projected { get; set; }
	float ProximityRadiusFactor { get; set; }
	float RandomRotation { get; set; }
	float RandomSize { get; set; }
	float Rotation { get; set; }
	float Size { get; set; }
}
