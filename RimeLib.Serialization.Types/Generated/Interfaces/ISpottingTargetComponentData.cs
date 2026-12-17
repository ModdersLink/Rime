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

/// <summary>SpottingTargetComponentData, in Havana, Venice, Warsaw.</summary>
public interface ISpottingTargetComponentData : IComponentData
{
	float ActiveSpottedTime { get; set; }
	float ActiveSpottedTimeMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool CalculateAngleOutsideBoundingSphere { get; set; }
	/// <summary>In Havana.</summary>
	bool CanBePassiveSpotted { get; set; }
	float PassiveSpottedTime { get; set; }
	float PassiveSpottedTimeMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float RadarSpottedSpeedThresholdOverride { get; set; }
	float SpotOnFireMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	bool SpottableWhenNotControlled { get; set; }
	bool TargetBoundingBoxCenter { get; set; }
}
