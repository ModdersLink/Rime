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
	/// MeleeEntityCommonData, declared in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IMeleeEntityCommonData :
		IDataContainerPolicyAsset,
		IAsset
	{
		/// <remarks>
		/// MeleeBinding: 'CharacterMeleeBinding' in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable in Casablanca, none in DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Default: { TriggerMelee: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeKill: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SelfActor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OtherActor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeActive: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, { TriggerMelee: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SelfActor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OtherActor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeActive: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in DAI, { TriggerMelee: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DefendMelee: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeKill: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SelfActor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, OtherActor: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeActive: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Havana, Tunguska, Warsaw, { TriggerMelee: { AssetId: -1 }, SelfActor: { AssetId: -1 }, OtherActor: { AssetId: -1 }, MeleeActive: { AssetId: -1 } } in Venice.<br/>
		/// </remarks>
		ICharacterMeleeBinding MeleeBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeCommonBinding: 'CharacterMeleeCommonBinding' in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable in Casablanca, none in DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Default: { MeleeDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeSequenceTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeAborted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsTimeToKill: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CloseToTarget: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeWeaponId: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, InteractionOnBack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeSwingPredictedOutcome: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimatableBlocksMeleeAction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, { MeleeDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeDefenceTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeSequenceTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeAborted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CloseToTarget: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in DAI, { MeleeDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DefendEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeDefenceTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeSequenceTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeAborted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsTimeToKill: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CloseToTarget: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Restrained: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RestrainDefendEnded: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeWeaponClass: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FastTakedown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FreezeTakedown: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FreezeTakeDownVariant: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Havana, { MeleeDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DefendEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeDefenceTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeSequenceTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeAborted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsTimeToKill: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CloseToTarget: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeWeaponId: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WeaponType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeSwingPredictedOutcome: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimatableBlocksMeleeAction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Tunguska, { MeleeDistance: { AssetId: -1 }, MeleeAngle: { AssetId: -1 }, MeleeDefenceTime: { AssetId: -1 }, MeleeSequenceTime: { AssetId: -1 }, MeleeAborted: { AssetId: -1 }, CloseToTarget: { AssetId: -1 }, MeleeType: { AssetId: -1 } } in Venice, { MeleeDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeAngle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DefendEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeDefenceTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeSequenceTime: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeAborted: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsTimeToKill: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CloseToTarget: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Warsaw.<br/>
		/// </remarks>
		ICharacterMeleeCommonBinding MeleeCommonBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProneOnBack: 'MeleeModifierDirectionData' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { Front: { KillDeadline: 3.0, MeleeEndDelay: 4.0 }, Right: { KillDeadline: 3.0, MeleeEndDelay: 4.0 }, Left: { KillDeadline: 3.0, MeleeEndDelay: 4.0 }, Back: { KillDeadline: 3.0, MeleeEndDelay: 4.0 } } in Casablanca.<br/>
		/// </remarks>
		IMeleeModifierDirectionData ProneOnBack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttackerBoneToAttachDefenderConnectBone: 'GameplayBones' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 2 in Casablanca, Tunguska.<br/>
		/// </remarks>
		GameplayBones AttackerBoneToAttachDefenderConnectBone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefenderBackBone: 'GameplayBones' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: -1 in Casablanca.<br/>
		/// </remarks>
		GameplayBones DefenderBackBone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerDelay: 'Float32' in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.0 in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float TriggerDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KillDeadline: 'Float32' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: 3.0 in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float KillDeadline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTotalTime: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 10.0 in Casablanca.<br/>
		/// </remarks>
		float MaxTotalTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTotalDistance: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 10.0 in Casablanca.<br/>
		/// </remarks>
		float MaxTotalDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrontAttackKillDeadline: 'Float32' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: 4.3 in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float FrontAttackKillDeadline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefendKillDeadline: 'Float32' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: 2.0 in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float DefendKillDeadline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReviveDelay: 'Float32' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: 3.0 in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float ReviveDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeEndDelay: 'Float32' in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Default: 4.0 in Casablanca, Havana, Tunguska, Venice, Warsaw, 3.0 in DAI.<br/>
		/// </remarks>
		float MeleeEndDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeAttackFrontZone: 'Float32' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: 70.0 in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float MeleeAttackFrontZone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeAttackBackZone: 'Float32' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: 90.0 in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float MeleeAttackBackZone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeAttackFrustumAngle: 'Float32' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: 90.0 in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float MeleeAttackFrustumAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeAttackDistance: 'Float32' in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Default: 3.0 in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float MeleeAttackDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAttackHeightDifference: 'Float32' in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Default: 1.2 in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float MaxAttackHeightDifference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KillDamage: 'Float32' in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Default: 100.0 in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float KillDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProneAttackType: 'AntEnumeration' in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IAntEnumeration? ProneAttackType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrouchAttackType: 'AntEnumeration' in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IAntEnumeration? CrouchAttackType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReviveAttackType: 'AntEnumeration' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: none in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		IAntEnumeration? ReviveAttackType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowContextualLethalFinish: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: false in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool AllowContextualLethalFinish
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableAbortPossibility: 'Boolean' in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool EnableAbortPossibility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefendWindow: 'Float32' in DAI, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Venice.<br/>
		/// Default: 0.0 in DAI, Venice.<br/>
		/// </remarks>
		float DefendWindow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KillDelay: 'Float32' in DAI, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Venice.<br/>
		/// Default: 1.0 in DAI, Venice.<br/>
		/// </remarks>
		float KillDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InvalidMeleeAttackZone: 'Float32' in DAI, Havana, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Havana, Venice, Warsaw.<br/>
		/// Default: 150.0 in DAI, Havana, Venice, Warsaw.<br/>
		/// </remarks>
		float InvalidMeleeAttackZone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefendWindowDelay: 'Float32' in Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Tunguska, Warsaw.<br/>
		/// Default: 0.0 in Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float DefendWindowDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefendWindowDuration: 'Float32' in Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Tunguska, Warsaw.<br/>
		/// Default: 2.0 in Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		float DefendWindowDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RestrainEndDeadline: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 4.5 in Havana.<br/>
		/// </remarks>
		float RestrainEndDeadline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FastTakedownEndDeadline: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 1.38 in Havana.<br/>
		/// </remarks>
		float FastTakedownEndDeadline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NonLethalTakeDownEndDeadline: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 4.9 in Havana.<br/>
		/// </remarks>
		float NonLethalTakeDownEndDeadline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableDefend: 'Boolean' in Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Tunguska, Warsaw.<br/>
		/// Default: true in Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool EnableDefend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
