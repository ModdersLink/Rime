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

/// <summary>AntAnimatableComponentMeshData, in Havana, Warsaw.</summary>
public interface IAntAnimatableComponentMeshData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float CameraRelativeOffsetX { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CameraRelativeOffsetY { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CameraRelativeOffsetZ { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CameraRelativeScaleX { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CameraRelativeScaleY { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CameraRelativeScaleZ { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IMeshAsset> Mesh { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	AntAnimatableComponentMeshRenderContext MeshRenderContext { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	AntAnimatableComponentMeshRenderType MeshRenderType { get; set; }
}
