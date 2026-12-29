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
	/// ControllableCustomizationGameplayAsset, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// </remarks>
	public interface IControllableCustomizationGameplayAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// IsKillSwitched: 'TweakableBool' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { SettingReference: { Item: null }, FallbackValue: false } in Kingston.<br/>
		/// </remarks>
		ITweakableBool IsKillSwitched
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Unlock: 'UnlockAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IUnlockAsset? Unlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AffectorsAppliedOnSpawn: 'AffectorAsset[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IAffectorAsset?> AffectorsAppliedOnSpawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Abilities: 'PlayerAbilityCustomization' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IPlayerAbilityCustomization? Abilities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SetChannelsOnSpawn: 'CharacterStateChannelValueData[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<ICharacterStateChannelValueData?> SetChannelsOnSpawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Identifier: 'UInt32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		uint Identifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
