///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// BulldozerTrapezoidAuraBuffEffectData, declared in PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IBulldozerTrapezoidAuraBuffEffectData :
		IBuffEffectData
	{
		/// <remarks>
		/// WeaponUnlock: 'WeaponUnlockAsset' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IWeaponUnlockAsset? WeaponUnlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Damage: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float Damage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Offset: 'Vec3' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IVec3 Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageType: 'DamageType' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 2 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IDamageType? DamageType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Material: 'MaterialDecl' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW1, PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { Packed: 0 } in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IMaterialDecl Material
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Period: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 1.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float Period
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Length: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float Length
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NearWidth: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float NearWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FarWidth: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float FarWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxYDifference: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float MaxYDifference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinPowerThreshold: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 0.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float MinPowerThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPowerThreshold: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 1.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float MaxPowerThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MechanicalDeviceDamageOnly: 'Boolean' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool MechanicalDeviceDamageOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Impulse: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 50.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float Impulse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyAtStartOfPeriod: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: true in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool ApplyAtStartOfPeriod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseShootTransform: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool UseShootTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponAsset: 'WeaponAsset' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IWeaponAsset? WeaponAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneRotation: 'Vec3' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW3.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in PVZGW3.<br/>
		/// </remarks>
		IVec3 BoneRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Bone: 'GameplayBones' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -1 in PVZGW3.<br/>
		/// </remarks>
		GameplayBones Bone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseCharacterTransformPitched: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool UseCharacterTransformPitched
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OcclusionIncludesCharactersDifferentTeam: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool OcclusionIncludesCharactersDifferentTeam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseBoneTransform: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool UseBoneTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OcclusionIncludesCharactersSameTeam: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool OcclusionIncludesCharactersSameTeam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreVictimIfOccluded: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool IgnoreVictimIfOccluded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
