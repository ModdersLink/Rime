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

/// <summary>CharacterPoseData, in Havana, Venice, Warsaw.</summary>
public interface ICharacterPoseData : IDataContainer
{
	Vec3 CollisionBoxMaxExpand { get; set; }
	Vec3 CollisionBoxMinExpand { get; set; }
	CharacterPoseCollisionType CollisionType { get; set; }
	Vec3 EyePosition { get; set; }
	float Height { get; set; }
	ILookConstraintsData LookConstraints { get; set; }
	CharacterPoseType PoseType { get; set; }
	float StepHeight { get; set; }
	List<Vec2> ThrottleModifierCurve { get; set; }
	List<IPoseTransitionTime> TransitionTimes { get; set; }
}
