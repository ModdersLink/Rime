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

/// <summary>TextureShaderParameter, in Havana, Venice, Warsaw.</summary>
public interface ITextureShaderParameter : IEbxSerializable
{
	string ParameterName { get; set; }
	CtrRef<ITextureBaseAsset> Value { get; set; }
}
