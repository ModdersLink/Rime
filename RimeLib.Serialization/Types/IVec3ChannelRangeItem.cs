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
	/// Vec3ChannelRangeItem, declared in Casablanca, Glacier, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Glacier, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IVec3ChannelRangeItem
	{
		/// <summary>
		/// The type of Vec3ChannelRangeItem.Vec3Channel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3ChannelData?: 'Vec3ChannelData' from Casablanca, Walrus.<br/>
		/// IPublicVec3ChannelRef: 'PublicVec3ChannelRef' from Glacier, Kingston.<br/>
		/// </remarks>
		public union Vec3ChannelUnion(IVec3ChannelData?, IPublicVec3ChannelRef);

		/// <summary>
		/// The type of Vec3ChannelRangeItem.LengthOutputChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Glacier, Kingston.<br/>
		/// </remarks>
		public union LengthOutputChannelUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <remarks>
		/// Vec3Channel: 'Vec3ChannelData' in Casablanca, Walrus, 'PublicVec3ChannelRef' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier, { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		Vec3ChannelUnion Vec3Channel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemMode: 'Vec3ItemMode' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		Vec3ItemMode ItemMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExecutionMode: 'Vec3ChannelRangeExecutionMode' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		Vec3ChannelRangeExecutionMode ExecutionMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Ranges: 'VelocityRangeItem[]' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		IList<IVelocityRangeItem> Ranges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LengthOutputChannel: 'FloatChannelData' in Casablanca, Walrus, 'PublicFloatChannelRef' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier, { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		LengthOutputChannelUnion LengthOutputChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
