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
	/// CharacterStateKeyframedIntChannelControllerData, declared in Casablanca, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICharacterStateKeyframedIntChannelControllerData :
		ICharacterStateBaseControllerData
	{
		/// <summary>
		/// The type of CharacterStateKeyframedIntChannelControllerData.Channels, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IIntChannelData?&gt;: 'IntChannelData[]' from Casablanca, Incom, Walrus.<br/>
		/// IList&lt;IPublicIntChannelRef&gt;: 'PublicIntChannelRef[]' from Kingston.<br/>
		/// </remarks>
		public union ChannelsUnion(IList<IIntChannelData?>, IList<IPublicIntChannelRef>);

		/// <remarks>
		/// Tracks: 'CharacterStateIntTrackData[]' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IList<ICharacterStateIntTrackData> Tracks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Channels: 'IntChannelData[]' in Casablanca, Incom, Walrus, 'PublicIntChannelRef[]' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		ChannelsUnion Channels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
