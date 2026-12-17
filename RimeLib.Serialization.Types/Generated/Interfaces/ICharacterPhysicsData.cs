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

/// <summary>CharacterPhysicsData, in Havana, Venice, Warsaw.</summary>
public interface ICharacterPhysicsData : IAsset
{
	bool AllowPoseChangeDuringTransition { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool AutoPushAwayFromWallsInProne { get; set; }
	CharacterStateType DefaultState { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float EnterSwimStateDepth { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ExitSwimStateDepth { get; set; }
	float InputAcceleration { get; set; }
	float JumpPenaltyFactor { get; set; }
	float JumpPenaltyTime { get; set; }
	float LadderAcceptAngle { get; set; }
	float LadderAcceptAnglePitch { get; set; }
	float Mass { get; set; }
	float MaxAscendAngle { get; set; }
	float PhysicalRadius { get; set; }
	RefArray<ICharacterPoseData> Poses { get; set; }
	int PushableObjectWeight { get; set; }
	float RadiusToPredictCollisionOnCharacters { get; set; }
	CtrRef<ICharacterSprintData> Sprint { get; set; }
	RefArray<ICharacterStateData> States { get; set; }
	/// <summary>In Venice.</summary>
	float WaterDepthLimit { get; set; }
}
