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
	/// SoldierEmoteNetworkedMessageMapping, declared in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface ISoldierEmoteNetworkedMessageMapping :
		IDataContainer
	{
		/// <summary>
		/// The type of SoldierEmoteNetworkedMessageMapping.Messages, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;UIMessageType&gt;: 'UIMessageType[]' from Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// IList&lt;int&gt;: 'Int32[]' from MOHW.<br/>
		/// </remarks>
		public union MessagesUnion(IList<UIMessageType>, IList<int>);

		/// <remarks>
		/// Emote: 'SoldierEmote' in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw, none in MOHW, Venice.<br/>
		/// Default: 0 in Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		SoldierEmote Emote
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Messages: 'UIMessageType[]' in Casablanca, Havana, Tunguska, Venice, Warsaw, 'Int32[]' in MOHW.<br/>
		/// Flags: none in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		MessagesUnion Messages
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
