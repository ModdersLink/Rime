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
	/// Vec3ChannelThresholdItem, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IVec3ChannelThresholdItem
	{
		/// <summary>
		/// The type of Vec3ChannelThresholdItem.Vec3Channel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3ChannelData?: 'Vec3ChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicVec3ChannelRef: 'PublicVec3ChannelRef' from Glacier, Kingston.<br/>
		/// </remarks>
		public union Vec3ChannelUnion(IVec3ChannelData?, IPublicVec3ChannelRef);

		/// <summary>
		/// The type of Vec3ChannelThresholdItem.Mode, which differs between games.
		/// </summary>
		/// <remarks>
		/// Vec3ItemMode: 'Vec3ItemMode' from Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Vec3ChannelThresholdVec3ItemMode: 'Vec3ChannelThresholdVec3ItemMode' from Incom.<br/>
		/// </remarks>
		public union ModeUnion(Vec3ItemMode, Vec3ChannelThresholdVec3ItemMode);

		/// <summary>
		/// The type of Vec3ChannelThresholdItem.LengthOutputChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Glacier, Kingston.<br/>
		/// </remarks>
		public union LengthOutputChannelUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <remarks>
		/// Vec3Channel: 'Vec3ChannelData' in Casablanca, Incom, Walrus, 'PublicVec3ChannelRef' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier, { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		Vec3ChannelUnion Vec3Channel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mode: 'Vec3ItemMode' in Casablanca, Glacier, Kingston, Walrus, 'Vec3ChannelThresholdVec3ItemMode' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		ModeUnion Mode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Thresholds: 'VelocityThresholdItem[]' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IList<IVelocityThresholdItem> Thresholds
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
