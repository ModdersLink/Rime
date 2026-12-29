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
	/// ChannelSetData, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IChannelSetData :
		IDataContainer
	{
		/// <summary>
		/// The type of ChannelSetData.Channel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ITransformChannelData?&gt;: 'TransformChannelData[]' from Casablanca, Incom, Walrus.<br/>
		/// IList&lt;IPublicTransformChannelRef&gt;: 'PublicTransformChannelRef[]' from Glacier, Kingston.<br/>
		/// </remarks>
		public union ChannelUnion(IList<ITransformChannelData?>, IList<IPublicTransformChannelRef>);

		/// <remarks>
		/// Channel: 'TransformChannelData[]' in Casablanca, Incom, Walrus, 'PublicTransformChannelRef[]' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		ChannelUnion Channel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DofSetListMapping: 'AntRef' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Blittable in Kingston.<br/>
		/// Default: { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef DofSetListMapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
