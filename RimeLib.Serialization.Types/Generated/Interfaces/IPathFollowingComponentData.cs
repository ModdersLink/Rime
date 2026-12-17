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

/// <summary>PathFollowingComponentData, in Havana, Venice, Warsaw.</summary>
public interface IPathFollowingComponentData : IComponentData
{
	/// <summary>In Venice, Warsaw.</summary>
	List<uint> AlternatePathfindingIndices { get; set; }
	/// <summary>In Havana.</summary>
	List<int> AlternatePathfindingLayers { get; set; }
	float MovementCorridorRadius { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint PreferredPathfindingIndex { get; set; }
	/// <summary>In Havana.</summary>
	PathfindingLayer PreferredPathfindingLayer { get; set; }
	float UpdatePathAtDistancePercent { get; set; }
}
