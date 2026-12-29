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
	/// CharacterStateKeyframedBoolChannelControllerData, declared in Casablanca, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICharacterStateKeyframedBoolChannelControllerData :
		ICharacterStateBaseControllerData
	{
		/// <summary>
		/// The type of CharacterStateKeyframedBoolChannelControllerData.Channels, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IBoolChannelData?&gt;: 'BoolChannelData[]' from Casablanca, Incom, Walrus.<br/>
		/// IList&lt;IPublicBoolChannelRef&gt;: 'PublicBoolChannelRef[]' from Kingston.<br/>
		/// </remarks>
		public union ChannelsUnion(IList<IBoolChannelData?>, IList<IPublicBoolChannelRef>);

		/// <remarks>
		/// Tracks: 'CharacterStateBoolTrackData[]' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IList<ICharacterStateBoolTrackData> Tracks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Channels: 'BoolChannelData[]' in Casablanca, Incom, Walrus, 'PublicBoolChannelRef[]' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		ChannelsUnion Channels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
