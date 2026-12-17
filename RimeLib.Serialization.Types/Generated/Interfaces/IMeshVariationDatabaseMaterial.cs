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

/// <summary>MeshVariationDatabaseMaterial, in Havana, Venice, Warsaw.</summary>
public interface IMeshVariationDatabaseMaterial : IEbxSerializable
{
	CtrRef<IMeshMaterial> Material { get; set; }
	CtrRef<IMeshMaterialVariation> MaterialVariation { get; set; }
	List<ITextureShaderParameter> TextureParameters { get; set; }
}
