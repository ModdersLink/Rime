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
	/// PassivePlayerAbilityAsset, declared in Casablanca, Glacier, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Walrus.<br/>
	/// Default of PlayerAbilityAsset.Category: 9 in Casablanca, Walrus.<br/>
	/// </remarks>
	public interface IPassivePlayerAbilityAsset :
		IPlayerAbilityAsset
	{
		/// <summary>
		/// The type of PassivePlayerAbilityAsset.SetChannels, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IMotionMachineChannelValueData?&gt;: 'MotionMachineChannelValueData[]' from Glacier.<br/>
		/// IList&lt;ICharacterStateChannelValueData?&gt;: 'CharacterStateChannelValueData[]' from Kingston.<br/>
		/// </remarks>
		public union SetChannelsUnion(IList<IMotionMachineChannelValueData?>, IList<ICharacterStateChannelValueData?>);

		/// <remarks>
		/// SetChannels: 'MotionMachineChannelValueData[]' in Glacier, 'CharacterStateChannelValueData[]' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		SetChannelsUnion SetChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EquippedWeaponUnlocks: 'UnlockAsset[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IUnlockAsset?> EquippedWeaponUnlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateDynamicWeaponModifiersOnActivation: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool UpdateDynamicWeaponModifiersOnActivation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
