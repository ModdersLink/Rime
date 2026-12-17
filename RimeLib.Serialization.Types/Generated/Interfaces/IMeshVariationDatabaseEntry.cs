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

/// <summary>MeshVariationDatabaseEntry, in Havana, Venice, Warsaw.</summary>
public interface IMeshVariationDatabaseEntry : IEbxSerializable
{
	List<IMeshVariationDatabaseMaterial> Materials { get; set; }
	CtrRef<IMeshAsset> Mesh { get; set; }
	uint VariationAssetNameHash { get; set; }
}
