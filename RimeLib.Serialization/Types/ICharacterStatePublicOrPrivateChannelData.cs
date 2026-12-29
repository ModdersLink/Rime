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
	/// CharacterStatePublicOrPrivateChannelData, declared in Casablanca, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Walrus.<br/>
	/// </remarks>
	public interface ICharacterStatePublicOrPrivateChannelData
	{
		/// <remarks>
		/// PublicChannel: 'CharacterStatePublicChannelData' in Casablanca, Walrus.<br/>
		/// Flags: none in Casablanca, Walrus.<br/>
		/// </remarks>
		ICharacterStatePublicChannelData? PublicChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrivateChannel: 'ChannelData' in Casablanca, Walrus.<br/>
		/// Flags: none in Casablanca, Walrus.<br/>
		/// </remarks>
		IChannelData? PrivateChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
