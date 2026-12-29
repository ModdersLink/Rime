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
	/// VelocityRangeItem, declared in Casablanca, Glacier, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Kingston, Walrus, Blittable | ValueType in Glacier.<br/>
	/// </remarks>
	public interface IVelocityRangeItem
	{
		/// <summary>
		/// The type of VelocityRangeItem.InsideRangeChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca, Walrus.<br/>
		/// IPublicBoolChannelRef: 'PublicBoolChannelRef' from Glacier, Kingston.<br/>
		/// </remarks>
		public union InsideRangeChannelUnion(IBoolChannelData?, IPublicBoolChannelRef);

		/// <summary>
		/// The type of VelocityRangeItem.IntChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IIntChannelData?: 'IntChannelData' from Casablanca, Walrus.<br/>
		/// IPublicIntChannelRef: 'PublicIntChannelRef' from Glacier, Kingston.<br/>
		/// </remarks>
		public union IntChannelUnion(IIntChannelData?, IPublicIntChannelRef);

		/// <summary>
		/// The type of VelocityRangeItem.BoolChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca, Walrus.<br/>
		/// IPublicBoolChannelRef: 'PublicBoolChannelRef' from Glacier, Kingston.<br/>
		/// </remarks>
		public union BoolChannelUnion(IBoolChannelData?, IPublicBoolChannelRef);

		/// <remarks>
		/// Min: 'Float32' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		float Min
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Max: 'Float32' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		float Max
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InsideRangeChannel: 'BoolChannelData' in Casablanca, Walrus, 'PublicBoolChannelRef' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier, { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		InsideRangeChannelUnion InsideRangeChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ValueToSet: 'Int32' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		int ValueToSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntChannel: 'IntChannelData' in Casablanca, Walrus, 'PublicIntChannelRef' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier, { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		IntChannelUnion IntChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoolChannel: 'BoolChannelData' in Casablanca, Walrus, 'PublicBoolChannelRef' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier, { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		BoolChannelUnion BoolChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
