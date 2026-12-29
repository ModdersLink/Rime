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
	/// InputIndexChannelMapping, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IInputIndexChannelMapping
	{
		/// <summary>
		/// The type of InputIndexChannelMapping.ChannelData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMotionMachinePublicChannelData?: 'MotionMachinePublicChannelData' from Glacier.<br/>
		/// ICharacterStatePublicChannelData?: 'CharacterStatePublicChannelData' from Kingston.<br/>
		/// </remarks>
		public union ChannelDataUnion(IMotionMachinePublicChannelData?, ICharacterStatePublicChannelData?);

		/// <remarks>
		/// ChannelData: 'MotionMachinePublicChannelData' in Glacier, 'CharacterStatePublicChannelData' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ChannelDataUnion ChannelData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Delegate: '_type_0x19788b05' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		_type_0x19788b05 Delegate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Index: 'Int32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		int Index
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputMode: 'FilterChannelInputMode' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		FilterChannelInputMode InputMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
