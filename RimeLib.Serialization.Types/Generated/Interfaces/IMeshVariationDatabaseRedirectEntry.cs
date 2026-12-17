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

/// <summary>MeshVariationDatabaseRedirectEntry, in Havana, Warsaw.</summary>
public interface IMeshVariationDatabaseRedirectEntry : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IMeshAsset> Mesh { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint VariationAssetNameHash { get; set; }
}
