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
	/// CharacterStateKeyframedTransformChannelControllerData, declared in Casablanca, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICharacterStateKeyframedTransformChannelControllerData :
		ICharacterStateBaseControllerData
	{
		/// <summary>
		/// The type of CharacterStateKeyframedTransformChannelControllerData.Channels, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ITransformChannelData?&gt;: 'TransformChannelData[]' from Casablanca, Incom, Walrus.<br/>
		/// IList&lt;IPublicTransformChannelRef&gt;: 'PublicTransformChannelRef[]' from Kingston.<br/>
		/// </remarks>
		public union ChannelsUnion(IList<ITransformChannelData?>, IList<IPublicTransformChannelRef>);

		/// <remarks>
		/// Tracks: 'CharacterStateTransformTrackData[]' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IList<ICharacterStateTransformTrackData> Tracks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Channels: 'TransformChannelData[]' in Casablanca, Incom, Walrus, 'PublicTransformChannelRef[]' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		ChannelsUnion Channels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsAdditive: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool IsAdditive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
