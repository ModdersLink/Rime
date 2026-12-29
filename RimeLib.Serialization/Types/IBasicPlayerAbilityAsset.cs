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
	/// BasicPlayerAbilityAsset, declared in Casablanca, Glacier, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IBasicPlayerAbilityAsset :
		ICorrectedPlayerAbilityAsset
	{
		/// <summary>
		/// The type of BasicPlayerAbilityAsset.SetChannelsWhenActivating, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ICharacterStateChannelValueData?&gt;: 'CharacterStateChannelValueData[]' from Casablanca, Kingston, Walrus.<br/>
		/// IList&lt;IMotionMachineChannelValueData?&gt;: 'MotionMachineChannelValueData[]' from Glacier.<br/>
		/// </remarks>
		public union SetChannelsWhenActivatingUnion(IList<ICharacterStateChannelValueData?>, IList<IMotionMachineChannelValueData?>);

		/// <summary>
		/// The type of BasicPlayerAbilityAsset.SetChannelsWhenActive, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ICharacterStateChannelValueData?&gt;: 'CharacterStateChannelValueData[]' from Casablanca, Kingston, Walrus.<br/>
		/// IList&lt;IMotionMachineChannelValueData?&gt;: 'MotionMachineChannelValueData[]' from Glacier.<br/>
		/// </remarks>
		public union SetChannelsWhenActiveUnion(IList<ICharacterStateChannelValueData?>, IList<IMotionMachineChannelValueData?>);

		/// <summary>
		/// The type of BasicPlayerAbilityAsset.SetChannelsWhenSpawned, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IMotionMachineChannelValueData?&gt;: 'MotionMachineChannelValueData[]' from Glacier.<br/>
		/// IList&lt;ICharacterStateChannelValueData?&gt;: 'CharacterStateChannelValueData[]' from Kingston.<br/>
		/// </remarks>
		public union SetChannelsWhenSpawnedUnion(IList<IMotionMachineChannelValueData?>, IList<ICharacterStateChannelValueData?>);

		/// <remarks>
		/// ActiveTime: 'Float32' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		float ActiveTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivationTime: 'Float32' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		float ActivationTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RechargeTime: 'Float32' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		float RechargeTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputQueueApplyOrder: 'Int32' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: 0 in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		int InputQueueApplyOrder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockingChannels: 'CharacterStateRequiredChannelValueData[]' in Casablanca, Walrus.<br/>
		/// Flags: none in Casablanca, Walrus.<br/>
		/// </remarks>
		IList<ICharacterStateRequiredChannelValueData?> BlockingChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SetChannelsWhenActivating: 'CharacterStateChannelValueData[]' in Casablanca, Kingston, Walrus, 'MotionMachineChannelValueData[]' in Glacier.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		SetChannelsWhenActivatingUnion SetChannelsWhenActivating
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SetChannelsWhenActive: 'CharacterStateChannelValueData[]' in Casablanca, Kingston, Walrus, 'MotionMachineChannelValueData[]' in Glacier.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		SetChannelsWhenActiveUnion SetChannelsWhenActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InfiniteActiveTime: 'Boolean' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		bool InfiniteActiveTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequireHoldDuringActiveTime: 'Boolean' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		bool RequireHoldDuringActiveTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InfiniteActivationTime: 'Boolean' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		bool InfiniteActivationTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequireHoldDuringActivationTime: 'Boolean' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		bool RequireHoldDuringActivationTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InfiniteRechargeTime: 'Boolean' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		bool InfiniteRechargeTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableOnRecharge: 'Boolean' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		bool DisableOnRecharge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableOnPlayerExit: 'Boolean' in Casablanca, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Walrus.<br/>
		/// Default: false in Casablanca, Walrus.<br/>
		/// </remarks>
		bool DisableOnPlayerExit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableOnControllableDeath: 'Boolean' in Casablanca, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Walrus.<br/>
		/// Default: false in Casablanca, Walrus.<br/>
		/// </remarks>
		bool DisableOnControllableDeath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RemoveOnDisable: 'Boolean' in Casablanca, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Walrus.<br/>
		/// Default: false in Casablanca, Walrus.<br/>
		/// </remarks>
		bool RemoveOnDisable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportsInputQueue: 'Boolean' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: false in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		bool SupportsInputQueue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivateWhenButtonIsDown: 'Boolean' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		bool ActivateWhenButtonIsDown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// switching: 'AbilitySwitchingData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IAbilitySwitchingData?> switching
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x340dd235: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0x340dd235
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StateTimeMultiplier: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.0 in Glacier.<br/>
		/// </remarks>
		float StateTimeMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StateTimeMultiplierStates: 'PlayerAbilityState[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<PlayerAbilityState> StateTimeMultiplierStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x810941af: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint _field_0x810941af
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StateTimeMultiplierConfig: 'AbilityStateTimeMultiplierData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IAbilityStateTimeMultiplierData?> StateTimeMultiplierConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnPlayerExitBehaviour: 'OnPlayerExitAbilityBehaviour' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		OnPlayerExitAbilityBehaviour OnPlayerExitBehaviour
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableOnOwnerDeath: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool DisableOnOwnerDeath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockingChannelRules: 'AbilityBlockingChannelRuleBase[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IAbilityBlockingChannelRuleBase?> BlockingChannelRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockingAffectors: 'AbilityBlockingAffectorRule[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IAbilityBlockingAffectorRule?> BlockingAffectors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SetChannelsWhenSpawned: 'MotionMachineChannelValueData[]' in Glacier, 'CharacterStateChannelValueData[]' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		SetChannelsWhenSpawnedUnion SetChannelsWhenSpawned
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReactivateOnPlayerReenter: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool ReactivateOnPlayerReenter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateDynamicWeaponModifiersOnActivation: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool UpdateDynamicWeaponModifiersOnActivation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BasicPlayerAbilityAssetAggregateReference: 'PackedEnumerationInt' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { Item: null } in Glacier, Kingston.<br/>
		/// </remarks>
		IPackedEnumerationInt BasicPlayerAbilityAssetAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x855b1b23: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool _field_0x855b1b23
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6acbaf88: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool _field_0x6acbaf88
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3f44af4a: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: true in Kingston.<br/>
		/// </remarks>
		bool _field_0x3f44af4a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
