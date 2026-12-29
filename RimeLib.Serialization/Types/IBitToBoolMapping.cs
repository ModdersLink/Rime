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
	/// BitToBoolMapping, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Kingston, Blittable | ValueType in Glacier.<br/>
	/// </remarks>
	public interface IBitToBoolMapping
	{
		/// <summary>
		/// The type of BitToBoolMapping.BoolOutputChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca.<br/>
		/// IPublicBoolChannelRef: 'PublicBoolChannelRef' from Glacier, Kingston.<br/>
		/// </remarks>
		public union BoolOutputChannelUnion(IBoolChannelData?, IPublicBoolChannelRef);

		/// <remarks>
		/// BitToTest: 'Int32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 1 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		int BitToTest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoolOutputChannel: 'BoolChannelData' in Casablanca, 'PublicBoolChannelRef' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier, { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		BoolOutputChannelUnion BoolOutputChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
