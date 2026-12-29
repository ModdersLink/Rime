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
	/// IsSpottedChannelMapping, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IIsSpottedChannelMapping
	{
		/// <summary>
		/// The type of IsSpottedChannelMapping.IsSpottedChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMotionMachinePublicBoolChannelData?: 'MotionMachinePublicBoolChannelData' from Glacier.<br/>
		/// ICharacterStatePublicBoolChannelData?: 'CharacterStatePublicBoolChannelData' from Kingston.<br/>
		/// </remarks>
		public union IsSpottedChannelUnion(IMotionMachinePublicBoolChannelData?, ICharacterStatePublicBoolChannelData?);

		/// <remarks>
		/// spottingTypeIndices: 'UInt32[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<uint> spottingTypeIndices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsSpottedChannel: 'MotionMachinePublicBoolChannelData' in Glacier, 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IsSpottedChannelUnion IsSpottedChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
