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

/// <summary>BallisticShieldWeaponData, in Warsaw.</summary>
public interface IBallisticShieldWeaponData : IWeaponData
{
	/// <summary>In Warsaw.</summary>
	Vec3 ADSMaxPitchOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 ADSMinPitchOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 ADSZeroPitchOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 CrouchMaxPitchOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 CrouchMinPitchOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 CrouchMoveMaxPitchOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 CrouchMoveMinPitchOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 CrouchMoveZeroPitchOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 CrouchZeroPitchOffset { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IObjectBlueprint> DestructionMeshBlueprint1p { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IObjectBlueprint> DestructionMeshBlueprint3p { get; set; }
	/// <summary>In Warsaw.</summary>
	float DestructionMeshHealth { get; set; }
	/// <summary>In Warsaw.</summary>
	float MaxHealth { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<IObjectBlueprint> PhysicsBlueprint { get; set; }
	/// <summary>In Warsaw.</summary>
	LinearTransform SprintOffset { get; set; }
}
