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

/// <summary>SoldierMeshData, in Venice.</summary>
public interface ISoldierMeshData : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	CtrRef<ISkinnedMeshAsset> Mesh { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IObjectBlueprint> MeshBlueprint { get; set; }
	/// <summary>In Venice.</summary>
	int RandomGroup { get; set; }
}
