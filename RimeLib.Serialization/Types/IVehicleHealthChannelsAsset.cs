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
	/// VehicleHealthChannelsAsset, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IVehicleHealthChannelsAsset :
		IAsset
	{
		/// <summary>
		/// The type of VehicleHealthChannelsAsset.CurrentHealth, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMotionMachinePublicFloatChannelData?: 'MotionMachinePublicFloatChannelData' from Glacier.<br/>
		/// ICharacterStatePublicFloatChannelData?: 'CharacterStatePublicFloatChannelData' from Kingston.<br/>
		/// </remarks>
		public union CurrentHealthUnion(IMotionMachinePublicFloatChannelData?, ICharacterStatePublicFloatChannelData?);

		/// <summary>
		/// The type of VehicleHealthChannelsAsset.CurrentHealthNormalized, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMotionMachinePublicFloatChannelData?: 'MotionMachinePublicFloatChannelData' from Glacier.<br/>
		/// ICharacterStatePublicFloatChannelData?: 'CharacterStatePublicFloatChannelData' from Kingston.<br/>
		/// </remarks>
		public union CurrentHealthNormalizedUnion(IMotionMachinePublicFloatChannelData?, ICharacterStatePublicFloatChannelData?);

		/// <summary>
		/// The type of VehicleHealthChannelsAsset.IsWreck, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMotionMachinePublicBoolChannelData?: 'MotionMachinePublicBoolChannelData' from Glacier.<br/>
		/// ICharacterStatePublicBoolChannelData?: 'CharacterStatePublicBoolChannelData' from Kingston.<br/>
		/// </remarks>
		public union IsWreckUnion(IMotionMachinePublicBoolChannelData?, ICharacterStatePublicBoolChannelData?);

		/// <summary>
		/// The type of VehicleHealthChannelsAsset.DamageState, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMotionMachinePublicIntChannelData?: 'MotionMachinePublicIntChannelData' from Glacier.<br/>
		/// ICharacterStatePublicIntChannelData?: 'CharacterStatePublicIntChannelData' from Kingston.<br/>
		/// </remarks>
		public union DamageStateUnion(IMotionMachinePublicIntChannelData?, ICharacterStatePublicIntChannelData?);

		/// <summary>
		/// The type of VehicleHealthChannelsAsset.MaxHealth, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMotionMachinePublicFloatChannelData?: 'MotionMachinePublicFloatChannelData' from Glacier.<br/>
		/// ICharacterStatePublicFloatChannelData?: 'CharacterStatePublicFloatChannelData' from Kingston.<br/>
		/// </remarks>
		public union MaxHealthUnion(IMotionMachinePublicFloatChannelData?, ICharacterStatePublicFloatChannelData?);

		/// <remarks>
		/// DamageStateChanged: 'MotionMachinePublicBoolChannelData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMotionMachinePublicBoolChannelData? DamageStateChanged
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsDisabled: 'MotionMachinePublicBoolChannelData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMotionMachinePublicBoolChannelData? IsDisabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentHealth: 'MotionMachinePublicFloatChannelData' in Glacier, 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		CurrentHealthUnion CurrentHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentHealthNormalized: 'MotionMachinePublicFloatChannelData' in Glacier, 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		CurrentHealthNormalizedUnion CurrentHealthNormalized
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxArmor: 'MotionMachinePublicFloatChannelData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMotionMachinePublicFloatChannelData? MaxArmor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsWreck: 'MotionMachinePublicBoolChannelData' in Glacier, 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IsWreckUnion IsWreck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentArmor: 'MotionMachinePublicFloatChannelData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMotionMachinePublicFloatChannelData? CurrentArmor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageState: 'MotionMachinePublicIntChannelData' in Glacier, 'CharacterStatePublicIntChannelData' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		DamageStateUnion DamageState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHealth: 'MotionMachinePublicFloatChannelData' in Glacier, 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		MaxHealthUnion MaxHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentArmorNormalized: 'MotionMachinePublicFloatChannelData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMotionMachinePublicFloatChannelData? CurrentArmorNormalized
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
