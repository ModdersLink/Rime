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

/// <summary>RailRideHeliData, in Havana, Warsaw.</summary>
public interface IRailRideHeliData : IGameComponentEntityData
{
	/// <summary>In Havana, Warsaw.</summary>
	float AngularApproachFast { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AngularApproachSlow { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ApplySpeedFix { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Blend { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	LinearTransform BlendTransform { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Braking { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool EnablePointToOverride { get; set; }
	/// <summary>In Havana.</summary>
	bool FollowTarget { get; set; }
	/// <summary>In Havana.</summary>
	float FollowTargetHeight { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 FollowTargetPos { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 PointToOverride { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	LinearTransform ReferenceTransform { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	LinearTransform RootTransform { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int SimulationStepsPerFrame { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SoundAccelToThrottleMult { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SoundSpeedToThrottleMult { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SpeedMultiplier { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TiltAccelMult { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TiltMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float TiltSpeedMult { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool TransformWaypoints { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UseSegmentExternalTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VeerDurationMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VeerDurationMin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VeerHeadingOffsetMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VeerHeadingOffsetMin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VeerPositionOffsetMax { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float VeerPositionOffsetMin { get; set; }
}
