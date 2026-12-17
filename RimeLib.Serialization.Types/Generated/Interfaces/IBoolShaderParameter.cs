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

/// <summary>BoolShaderParameter, in Havana, Venice, Warsaw.</summary>
public interface IBoolShaderParameter : IEbxSerializable
{
	string ParameterName { get; set; }
	bool Value { get; set; }
}
