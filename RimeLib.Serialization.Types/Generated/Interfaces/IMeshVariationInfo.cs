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

/// <summary>MeshVariationInfo, in Venice.</summary>
public interface IMeshVariationInfo : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	CtrRef<IMeshAsset> MeshAsset { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IMeshAsset> OrigMeshAsset { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IObjectVariation> VariationAsset { get; set; }
}
