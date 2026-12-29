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
	/// CharacterStateKeyframedFloatChannelControllerData, declared in Casablanca, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICharacterStateKeyframedFloatChannelControllerData :
		ICharacterStateBaseControllerData
	{
		/// <summary>
		/// The type of CharacterStateKeyframedFloatChannelControllerData.Channels, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IFloatChannelData?&gt;: 'FloatChannelData[]' from Casablanca, Incom, Walrus.<br/>
		/// IList&lt;IPublicFloatChannelRef&gt;: 'PublicFloatChannelRef[]' from Kingston.<br/>
		/// </remarks>
		public union ChannelsUnion(IList<IFloatChannelData?>, IList<IPublicFloatChannelRef>);

		/// <remarks>
		/// Tracks: 'CharacterStateFloatTrackData[]' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IList<ICharacterStateFloatTrackData> Tracks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Channels: 'FloatChannelData[]' in Casablanca, Incom, Walrus, 'PublicFloatChannelRef[]' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		ChannelsUnion Channels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
