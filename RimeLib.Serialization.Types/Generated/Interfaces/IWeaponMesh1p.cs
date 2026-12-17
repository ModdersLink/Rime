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

/// <summary>WeaponMesh1p, in Havana, Warsaw.</summary>
public interface IWeaponMesh1p : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ISkinnedMeshAsset> Mesh { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ISkinnedMeshAsset> MeshZoom { get; set; }
}
