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

/// <summary>MaterialGridData, in Havana, Venice, Warsaw.</summary>
public interface IMaterialGridData : IAsset
{
	uint DefaultMaterialIndex { get; set; }
	List<IMaterialInteractionGridRow> InteractionGrid { get; set; }
	List<uint> MaterialIndexMap { get; set; }
	List<IMaterialRelationPropertyPair> MaterialProperties { get; set; }
}
