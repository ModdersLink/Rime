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
	/// PublicVec3ChannelRef, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Glacier, ValueType in Kingston.<br/>
	/// </remarks>
	public interface IPublicVec3ChannelRef
	{
		/// <summary>
		/// The type of PublicVec3ChannelRef.PrivateChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3ChannelRef: 'Vec3ChannelRef' from Glacier.<br/>
		/// IVec3ChannelData?: 'Vec3ChannelData' from Kingston.<br/>
		/// </remarks>
		public union PrivateChannelUnion(IVec3ChannelRef, IVec3ChannelData?);

		/// <remarks>
		/// PrivateChannel: 'Vec3ChannelRef' in Glacier, 'Vec3ChannelData' in Kingston.<br/>
		/// Flags: Blittable in Glacier, none in Kingston.<br/>
		/// Default: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } in Glacier.<br/>
		/// </remarks>
		PrivateChannelUnion PrivateChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
