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

/// <summary>PathfindingBuildSettingsAsset, in Venice.</summary>
public interface IPathfindingBuildSettingsAsset : IAsset
{
	/// <summary>In Venice.</summary>
	float AdditionalInwardsSmoothingDist { get; set; }
	/// <summary>In Venice.</summary>
	float EntityHeight { get; set; }
	/// <summary>In Venice.</summary>
	float EntityRadius { get; set; }
	/// <summary>In Venice.</summary>
	float GridSideLength { get; set; }
	/// <summary>In Venice.</summary>
	bool LeaveSmallIslandsTouchingPortals { get; set; }
	/// <summary>In Venice.</summary>
	float MaxStep { get; set; }
	/// <summary>In Venice.</summary>
	float MaxWalkableSlope { get; set; }
	/// <summary>In Venice.</summary>
	float MinIslandSurfaceArea { get; set; }
	/// <summary>In Venice.</summary>
	bool OptimizeForAxisAligned { get; set; }
	/// <summary>In Venice.</summary>
	uint TerrainSamplingStep { get; set; }
	/// <summary>In Venice.</summary>
	bool TesselateForPathingAccuracy { get; set; }
	/// <summary>In Venice.</summary>
	bool UseEnhancedTerrainTracking { get; set; }
	/// <summary>In Venice.</summary>
	float VoxSize { get; set; }
}
