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

/// <summary>AILocoMoveTaskData, in Havana, Venice, Warsaw.</summary>
public interface IAILocoMoveTaskData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	float AlmostFinishedDistance { get; set; }
	AntPoseEnum EnterPose { get; set; }
	AntPoseEnum ExitPose { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool OnlySignalAlmostFinishedWhenMovingTowardsWaypoint { get; set; }
	bool OverrideAngle { get; set; }
	bool UseClientPosition { get; set; }
	/// <summary>In Havana.</summary>
	bool UseWayPointRadiusAsAlmostFinishedDistance { get; set; }
	float WaitTime { get; set; }
	Vec3 WantedPos { get; set; }
	float WorldAngle { get; set; }
}
