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

/// <summary>AILocoCoverTaskData, in Havana, Venice, Warsaw.</summary>
public interface IAILocoCoverTaskData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float AlignOffsetAlong { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float AlignOffsetPerpendicular { get; set; }
	AntPoseEnum CoverPose { get; set; }
	AntCoverEnum CoverType { get; set; }
	float DistanceToNextWaypoint { get; set; }
	CoverEnterStrategy EnterStrategy { get; set; }
	float ExitAngle { get; set; }
	AntPoseEnum ExitPose { get; set; }
	CoverExitStyle ExitStyle { get; set; }
	bool ForceExitCover { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CoverIdleType IdleBehavior { get; set; }
	float OffsetLength { get; set; }
	CoverPeekType PeekOut { get; set; }
	/// <summary>In Havana.</summary>
	float PeekRandom { get; set; }
	/// <summary>In Havana.</summary>
	float PeekTime { get; set; }
	CoverFireType PrepareFireType { get; set; }
	Vec3 ThreatPosition { get; set; }
	bool UseClientPosition { get; set; }
	float WaitTime { get; set; }
	Vec3 WantedPos { get; set; }
	float WorldAngle { get; set; }
}
