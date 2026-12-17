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

/// <summary>MissileSurfaceAdaptionComponentData, in Warsaw.</summary>
public interface IMissileSurfaceAdaptionComponentData : IGameComponentData
{
	/// <summary>In Warsaw.</summary>
	bool DisableNearTarget { get; set; }
	/// <summary>In Warsaw.</summary>
	float DisableNearTargetRadius { get; set; }
	/// <summary>In Warsaw.</summary>
	bool EnableSurfaceAdaption { get; set; }
	/// <summary>In Warsaw.</summary>
	int LookAheadSteps { get; set; }
	/// <summary>In Warsaw.</summary>
	float LookAheadTime { get; set; }
	/// <summary>In Warsaw.</summary>
	float MinElevationDifference { get; set; }
	/// <summary>In Warsaw.</summary>
	float TargetElevation { get; set; }
}
