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
	/// CharacterStateKeyframedVec3ChannelControllerData, declared in Casablanca, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICharacterStateKeyframedVec3ChannelControllerData :
		ICharacterStateBaseControllerData
	{
		/// <summary>
		/// The type of CharacterStateKeyframedVec3ChannelControllerData.Channels, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IVec3ChannelData?&gt;: 'Vec3ChannelData[]' from Casablanca, Walrus.<br/>
		/// IList&lt;IPublicVec3ChannelRef&gt;: 'PublicVec3ChannelRef[]' from Kingston.<br/>
		/// </remarks>
		public union ChannelsUnion(IList<IVec3ChannelData?>, IList<IPublicVec3ChannelRef>);

		/// <remarks>
		/// Tracks: 'CharacterStateVec3TrackData[]' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		IList<ICharacterStateVec3TrackData> Tracks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Channels: 'Vec3ChannelData[]' in Casablanca, Walrus, 'PublicVec3ChannelRef[]' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		ChannelsUnion Channels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
