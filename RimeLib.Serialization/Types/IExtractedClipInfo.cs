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
	/// ExtractedClipInfo, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IExtractedClipInfo
	{
		/// <summary>
		/// The type of ExtractedClipInfo.ChannelController, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICharacterStateKeyframedTransformChannelControllerData?: 'CharacterStateKeyframedTransformChannelControllerData' from Casablanca, Incom, Kingston, Walrus.<br/>
		/// IMotionMachineKeyframedTransformChannelControllerData?: 'MotionMachineKeyframedTransformChannelControllerData' from Glacier.<br/>
		/// </remarks>
		public union ChannelControllerUnion(ICharacterStateKeyframedTransformChannelControllerData?, IMotionMachineKeyframedTransformChannelControllerData?);

		/// <remarks>
		/// ChannelController: 'CharacterStateKeyframedTransformChannelControllerData' in Casablanca, Incom, Kingston, Walrus, 'MotionMachineKeyframedTransformChannelControllerData' in Glacier.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		ChannelControllerUnion ChannelController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Keyframes: 'Int32[]' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IList<int> Keyframes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
