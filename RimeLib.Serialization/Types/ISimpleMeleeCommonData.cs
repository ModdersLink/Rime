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
	/// SimpleMeleeCommonData, declared in PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface ISimpleMeleeCommonData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// MeleeBinding: 'SimpleMeleeComponentBinding' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW1, PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { TriggerMelee: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsRecovering: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsAttackerInSpecialMode: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsDefenderImmobilized: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsImmobilizedSpikeweed: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsAttacker: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsDefender: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsMeleeActive: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DistanceNormalized: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DefenderHeightOffset: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InTemptingRange: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, NormalizedTemptingDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TongueBonePos0: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TongueBonePos1: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TongueBonePos2: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TongueBonePos3: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsStriking: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HideDefender: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsDefenderImmune: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsDefenderEscaping: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW1, PVZGW2, { IsRecovering: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsDefender: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TriggerMelee: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsAttacker: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, HideDefender: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsMeleeActive: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsAttackEnding: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsForwardAttack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW3.<br/>
		/// </remarks>
		ISimpleMeleeComponentBinding MeleeBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefensibleEscapeSpeed: 'Vec3' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: { x: 0.0, y: 40.0, z: 5.0 } in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IVec3 DefensibleEscapeSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrepareTime: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 0.3 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float PrepareTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeStrikeTime: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 0.2 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float MeleeStrikeTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KillTime: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 1.5 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float KillTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecoveryTime: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 0.5 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float RecoveryTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndRecoveryAnimationTime: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 2.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float EndRecoveryAnimationTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeDefendZone: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 0.0 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float MeleeDefendZone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeAttackZone: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 150.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float MeleeAttackZone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeAttackDistance: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 3.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float MeleeAttackDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpecialModeExtraDistance: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 1.5 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float SpecialModeExtraDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TemptingRangeTime: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 0.25 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float TemptingRangeTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAttackHeightDifference: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 1.2 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float MaxAttackHeightDifference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KillDamage: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 100.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float KillDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefenderNormalAttachBone: 'GameplayBones' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 1 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		GameplayBones DefenderNormalAttachBone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefenderSpecialAttachBone: 'GameplayBones' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 1 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		GameplayBones DefenderSpecialAttachBone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EscapeTimeDelay: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 2.0 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float EscapeTimeDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EscapeHeightOffset: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 2.0 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float EscapeHeightOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KillOnDamage: 'Boolean' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: true in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		bool KillOnDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlignmentTime: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.1 in PVZGW3.<br/>
		/// </remarks>
		float AlignmentTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShiftedExtraAttackDistance: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1.5 in PVZGW3.<br/>
		/// </remarks>
		float ShiftedExtraAttackDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHeightDifference: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1.0 in PVZGW3.<br/>
		/// </remarks>
		float MaxHeightDifference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
