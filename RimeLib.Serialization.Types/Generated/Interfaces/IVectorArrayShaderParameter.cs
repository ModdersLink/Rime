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

/// <summary>VectorArrayShaderParameter, in Havana, Venice, Warsaw.</summary>
public interface IVectorArrayShaderParameter : IEbxSerializable
{
	string ParameterName { get; set; }
	ShaderParameterType ParameterType { get; set; }
	List<Vec4> Values { get; set; }
}
