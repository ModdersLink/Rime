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
	/// AttachChannelInfo, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Glacier, ValueType in Kingston.<br/>
	/// </remarks>
	public interface IAttachChannelInfo
	{
		/// <summary>
		/// The type of AttachChannelInfo.AttachToChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPublicIntChannelRef: 'PublicIntChannelRef' from Glacier.<br/>
		/// ICharacterStatePublicTransformChannelData?: 'CharacterStatePublicTransformChannelData' from Kingston.<br/>
		/// </remarks>
		public union AttachToChannelUnion(IPublicIntChannelRef, ICharacterStatePublicTransformChannelData?);

		/// <remarks>
		/// LastPlatformTransform: 'PublicTransformChannelRef' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, none in Kingston.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier, { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		IPublicTransformChannelRef LastPlatformTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachToChannel: 'PublicIntChannelRef' in Glacier, 'CharacterStatePublicTransformChannelData' in Kingston.<br/>
		/// Flags: Blittable in Glacier, none in Kingston.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		AttachToChannelUnion AttachToChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachToObject: 'PublicIntChannelRef' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, none in Kingston.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier, { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		IPublicIntChannelRef AttachToObject
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x064ee087: 'PublicBoolChannelRef' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		IPublicBoolChannelRef _field_0x064ee087
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
