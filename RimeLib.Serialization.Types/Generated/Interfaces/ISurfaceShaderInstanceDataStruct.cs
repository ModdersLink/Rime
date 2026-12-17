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

/// <summary>SurfaceShaderInstanceDataStruct, in Havana, Venice, Warsaw.</summary>
public interface ISurfaceShaderInstanceDataStruct : IEbxSerializable
{
	List<IBoolShaderParameter> BoolParameters { get; set; }
	CtrRef<ISurfaceShaderBaseAsset> Shader { get; set; }
	List<ITextureShaderParameter> TextureParameters { get; set; }
	List<IVectorArrayShaderParameter> VectorArrayParameters { get; set; }
	List<IVectorShaderParameter> VectorParameters { get; set; }
}
