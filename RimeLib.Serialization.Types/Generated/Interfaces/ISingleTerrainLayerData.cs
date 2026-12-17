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

/// <summary>SingleTerrainLayerData, in Havana, Venice, Warsaw.</summary>
public interface ISingleTerrainLayerData : ITerrainLayerData
{
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<ITerrainMeshScatteringType> MeshScatteringTypes { get; set; }
}
