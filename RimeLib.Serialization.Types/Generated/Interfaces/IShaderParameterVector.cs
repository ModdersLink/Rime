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

/// <summary>ShaderParameterVector, in Havana, Venice, Warsaw.</summary>
public interface IShaderParameterVector : IEbxSerializable
{
	string ParameterName { get; set; }
	Vec4 Value { get; set; }
}
