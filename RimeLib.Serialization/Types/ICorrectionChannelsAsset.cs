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
	/// CorrectionChannelsAsset, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface ICorrectionChannelsAsset :
		IAsset
	{
		/// <summary>
		/// The type of CorrectionChannelsAsset.PositionCorrection, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMotionMachinePublicVec3ChannelData?: 'MotionMachinePublicVec3ChannelData' from Glacier.<br/>
		/// ICharacterStatePublicVec3ChannelData?: 'CharacterStatePublicVec3ChannelData' from Kingston.<br/>
		/// </remarks>
		public union PositionCorrectionUnion(IMotionMachinePublicVec3ChannelData?, ICharacterStatePublicVec3ChannelData?);

		/// <remarks>
		/// PositionCorrection: 'MotionMachinePublicVec3ChannelData' in Glacier, 'CharacterStatePublicVec3ChannelData' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		PositionCorrectionUnion PositionCorrection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
