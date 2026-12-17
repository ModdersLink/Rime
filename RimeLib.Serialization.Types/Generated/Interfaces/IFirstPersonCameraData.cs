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

/// <summary>FirstPersonCameraData, in Havana, Venice, Warsaw.</summary>
public interface IFirstPersonCameraData : IDataContainer
{
	CtrRef<IWeaponLagSpringEffectData> CameraSpringEffect { get; set; }
	float MoveForwardModifier { get; set; }
	float MoveStrafeModifier { get; set; }
	Vec3 Offset { get; set; }
	float OffsetReleaseModifier { get; set; }
	float ReleaseModifier { get; set; }
	float ReleaseModifierPitch { get; set; }
	float ReleaseModifierRoll { get; set; }
	float ReleaseModifierYaw { get; set; }
	float RotatePitchModifier { get; set; }
	float RotateRollModifier { get; set; }
	float RotateYawModifier { get; set; }
	Vec3 Rotation { get; set; }
	float RotationAdditionToOffset { get; set; }
	Vec3 WeaponBaseOffset { get; set; }
	Vec3 WeaponLagRotationOffset { get; set; }
	CtrRef<IWeaponLagSpringEffectData> WeaponSpringEffect { get; set; }
	float ZoomMoveForwardModifier { get; set; }
	float ZoomMoveStrafeModifier { get; set; }
	float ZoomOffsetReleaseModifier { get; set; }
	float ZoomReleaseModifierPitch { get; set; }
	float ZoomReleaseModifierRoll { get; set; }
	float ZoomReleaseModifierYaw { get; set; }
	float ZoomRotatePitchModifier { get; set; }
	float ZoomRotateRollModifier { get; set; }
	float ZoomRotateYawModifier { get; set; }
}
