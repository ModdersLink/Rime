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
	/// TelemetryVehicleStateMapStruct, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface ITelemetryVehicleStateMapStruct
	{
		/// <summary>
		/// The type of TelemetryVehicleStateMapStruct.Channel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMotionMachinePublicChannelData?: 'MotionMachinePublicChannelData' from Glacier.<br/>
		/// ICharacterStatePublicChannelData?: 'CharacterStatePublicChannelData' from Kingston.<br/>
		/// </remarks>
		public union ChannelUnion(IMotionMachinePublicChannelData?, ICharacterStatePublicChannelData?);

		/// <remarks>
		/// Channel: 'MotionMachinePublicChannelData' in Glacier, 'CharacterStatePublicChannelData' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ChannelUnion Channel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// State: 'TelemetryVehicleStateEnum' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		TelemetryVehicleStateEnum State
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
