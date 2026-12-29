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
	/// CountedPlayerAbilityAsset, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface ICountedPlayerAbilityAsset :
		IPassivePlayerAbilityAsset
	{
		/// <summary>
		/// The type of CountedPlayerAbilityAsset.Capacity, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMotionMachinePublicIntChannelData?: 'MotionMachinePublicIntChannelData' from Glacier.<br/>
		/// ICharacterStatePublicIntChannelData?: 'CharacterStatePublicIntChannelData' from Kingston.<br/>
		/// </remarks>
		public union CapacityUnion(IMotionMachinePublicIntChannelData?, ICharacterStatePublicIntChannelData?);

		/// <summary>
		/// The type of CountedPlayerAbilityAsset.isFull, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMotionMachinePublicBoolChannelData?: 'MotionMachinePublicBoolChannelData' from Glacier.<br/>
		/// ICharacterStatePublicBoolChannelData?: 'CharacterStatePublicBoolChannelData' from Kingston.<br/>
		/// </remarks>
		public union isFullUnion(IMotionMachinePublicBoolChannelData?, ICharacterStatePublicBoolChannelData?);

		/// <summary>
		/// The type of CountedPlayerAbilityAsset.Count, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMotionMachinePublicIntChannelData?: 'MotionMachinePublicIntChannelData' from Glacier.<br/>
		/// ICharacterStatePublicIntChannelData?: 'CharacterStatePublicIntChannelData' from Kingston.<br/>
		/// </remarks>
		public union CountUnion(IMotionMachinePublicIntChannelData?, ICharacterStatePublicIntChannelData?);

		/// <remarks>
		/// Capacity: 'MotionMachinePublicIntChannelData' in Glacier, 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		CapacityUnion Capacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// isFull: 'MotionMachinePublicBoolChannelData' in Glacier, 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		isFullUnion isFull
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Count: 'MotionMachinePublicIntChannelData' in Glacier, 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		CountUnion Count
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCarryingCapacity: 'Int32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: -1 in Glacier, Kingston.<br/>
		/// </remarks>
		int MaxCarryingCapacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultPickupCount: 'Int32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1 in Glacier, Kingston.<br/>
		/// </remarks>
		int DefaultPickupCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultCount: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		int DefaultCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultDropCount: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: -1 in Glacier.<br/>
		/// </remarks>
		int DefaultDropCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssetLevelConfig: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool AssetLevelConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
