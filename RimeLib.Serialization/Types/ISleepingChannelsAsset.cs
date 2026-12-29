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
	/// SleepingChannelsAsset, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface ISleepingChannelsAsset :
		IAsset
	{
		/// <summary>
		/// The type of SleepingChannelsAsset.SleepingCooldown, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMotionMachinePublicIntChannelData?: 'MotionMachinePublicIntChannelData' from Glacier.<br/>
		/// ICharacterStatePublicIntChannelData?: 'CharacterStatePublicIntChannelData' from Kingston.<br/>
		/// </remarks>
		public union SleepingCooldownUnion(IMotionMachinePublicIntChannelData?, ICharacterStatePublicIntChannelData?);

		/// <summary>
		/// The type of SleepingChannelsAsset.IsSleeping, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMotionMachinePublicBoolChannelData?: 'MotionMachinePublicBoolChannelData' from Glacier.<br/>
		/// ICharacterStatePublicBoolChannelData?: 'CharacterStatePublicBoolChannelData' from Kingston.<br/>
		/// </remarks>
		public union IsSleepingUnion(IMotionMachinePublicBoolChannelData?, ICharacterStatePublicBoolChannelData?);

		/// <summary>
		/// The type of SleepingChannelsAsset.DisableSleeping, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMotionMachinePublicBoolChannelData?: 'MotionMachinePublicBoolChannelData' from Glacier.<br/>
		/// ICharacterStatePublicBoolChannelData?: 'CharacterStatePublicBoolChannelData' from Kingston.<br/>
		/// </remarks>
		public union DisableSleepingUnion(IMotionMachinePublicBoolChannelData?, ICharacterStatePublicBoolChannelData?);

		/// <remarks>
		/// SleepingCooldown: 'MotionMachinePublicIntChannelData' in Glacier, 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		SleepingCooldownUnion SleepingCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsSleeping: 'MotionMachinePublicBoolChannelData' in Glacier, 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IsSleepingUnion IsSleeping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableSleeping: 'MotionMachinePublicBoolChannelData' in Glacier, 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		DisableSleepingUnion DisableSleeping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
