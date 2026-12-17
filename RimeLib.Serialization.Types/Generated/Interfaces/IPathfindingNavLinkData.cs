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

/// <summary>PathfindingNavLinkData, in Havana.</summary>
public interface IPathfindingNavLinkData : IAsset
{
	/// <summary>In Havana.</summary>
	float MaxSnapDist { get; set; }
	/// <summary>In Havana.</summary>
	float MayUseDist { get; set; }
	/// <summary>In Havana.</summary>
	float MustUseDist { get; set; }
	/// <summary>In Havana.</summary>
	PathfindingNavLinkType NavLinkType { get; set; }
	/// <summary>In Havana.</summary>
	bool StopToUseLink { get; set; }
	/// <summary>In Havana.</summary>
	float TraversableObjectHeight { get; set; }
	/// <summary>In Havana.</summary>
	float TraversableObjectLength { get; set; }
	/// <summary>In Havana.</summary>
	float XZDistanceFromLinkStartToTraversableObject { get; set; }
	/// <summary>In Havana.</summary>
	float XZDistanceFromTraversableObjectToLinkEnd { get; set; }
}
