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

/// <summary>MeshAsset, in Havana, Venice, Warsaw.</summary>
public interface IMeshAsset : IAsset
{
	/// <summary>In Havana.</summary>
	bool AcceptProjectMultipleDecalEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CoverageValue { get; set; }
	float CullScale { get; set; }
	bool DestructionMaterialEnable { get; set; }
	EnlightenType EnlightenType { get; set; }
	CtrRef<IMeshLodGroup> LodGroup { get; set; }
	float LodScale { get; set; }
	/// <summary>In Havana.</summary>
	bool ManualDrawOrderEnable { get; set; }
	RefArray<IMeshMaterial> Materials { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ResourceRef MeshSetResource { get; set; }
	uint NameHash { get; set; }
	bool OccluderHighPriority { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool OccluderIsConservative { get; set; }
	bool OccluderMeshEnable { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ResourceRef OccluderMeshResource { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IProceduralAnimationTypeSimple> ProceduralAnimation { get; set; }
	bool StreamingEnable { get; set; }
}
