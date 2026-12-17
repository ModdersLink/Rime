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

/// <summary>MaterialRelationTerrainDestructionData, in Havana, Venice, Warsaw.</summary>
public interface IMaterialRelationTerrainDestructionData : IPhysicsPropertyRelationPropertyData
{
	float Depth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RelativeDepthDeviation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RelativeWidthDeviation { get; set; }
	float Width { get; set; }
}
