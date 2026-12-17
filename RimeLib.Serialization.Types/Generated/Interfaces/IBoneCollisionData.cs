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

/// <summary>BoneCollisionData, in Havana, Venice, Warsaw.</summary>
public interface IBoneCollisionData : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IAimAssistCollisionBoneData> AimAssistTarget { get; set; }
	HitReactionType AnimationHitReactionType { get; set; }
	int BoneAxis { get; set; }
	string BoneName { get; set; }
	float CapsuleLength { get; set; }
	Vec3 CapsuleOffset { get; set; }
	float CapsuleRadius { get; set; }
	bool DeactivateIfBehindWall { get; set; }
	Vec4 DebugDrawColor { get; set; }
	IPitchModifier MaxPitch { get; set; }
	IPitchModifier MinPitch { get; set; }
	bool UsePhysicsRotation { get; set; }
	bool ValidInHiLod { get; set; }
	bool ValidInLowLod { get; set; }
}
