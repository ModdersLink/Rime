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
	/// CharacterStateChannelReaderEntityData, declared in Casablanca, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICharacterStateChannelReaderEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of CharacterStateChannelReaderEntityData.Channels, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ICharacterStatePublicOrPrivateChannelData&gt;: 'CharacterStatePublicOrPrivateChannelData[]' from Casablanca, Walrus.<br/>
		/// IList&lt;ICharacterStatePublicChannelData?&gt;: 'CharacterStatePublicChannelData[]' from Incom, Kingston.<br/>
		/// </remarks>
		public union ChannelsUnion(IList<ICharacterStatePublicOrPrivateChannelData>, IList<ICharacterStatePublicChannelData?>);

		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 0 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Channels: 'CharacterStatePublicOrPrivateChannelData[]' in Casablanca, Walrus, 'CharacterStatePublicChannelData[]' in Incom, Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		ChannelsUnion Channels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlwaysEnabled: 'Boolean' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: false in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool AlwaysEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Query: 'QueryEntityResult' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { QueryEntityResultUniquID: 0, unused: 0 } in Kingston.<br/>
		/// </remarks>
		IQueryEntityResult Query
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformMode: 'ChannelTransformMode' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1 in Kingston.<br/>
		/// </remarks>
		ChannelTransformMode TransformMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseQuery: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool UseQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
