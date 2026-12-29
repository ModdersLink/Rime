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
	/// PublicTransformChannelRef, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Glacier, ValueType in Kingston.<br/>
	/// </remarks>
	public interface IPublicTransformChannelRef
	{
		/// <summary>
		/// The type of PublicTransformChannelRef.PrivateChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITransformChannelRef: 'TransformChannelRef' from Glacier.<br/>
		/// ITransformChannelData?: 'TransformChannelData' from Kingston.<br/>
		/// </remarks>
		public union PrivateChannelUnion(ITransformChannelRef, ITransformChannelData?);

		/// <remarks>
		/// PrivateChannel: 'TransformChannelRef' in Glacier, 'TransformChannelData' in Kingston.<br/>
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
