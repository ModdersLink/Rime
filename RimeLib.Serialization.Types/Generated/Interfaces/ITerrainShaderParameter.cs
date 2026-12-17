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

/// <summary>TerrainShaderParameter, in Havana, Warsaw.</summary>
public interface ITerrainShaderParameter : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	uint ParameterHandle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ParameterName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	TerrainShaderParameterDataType ParameterType { get; set; }
}
