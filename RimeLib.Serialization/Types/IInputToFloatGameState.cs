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
	/// InputToFloatGameState, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Incom, Kingston, Walrus, Blittable | ValueType in Glacier.<br/>
	/// </remarks>
	public interface IInputToFloatGameState
	{
		/// <summary>
		/// The type of InputToFloatGameState.Action, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, Incom, Walrus.<br/>
		/// EntryInputAction: 'EntryInputAction' from Glacier, Kingston.<br/>
		/// </remarks>
		public union ActionUnion(int, EntryInputAction);

		/// <summary>
		/// The type of InputToFloatGameState.ChannelData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Glacier.<br/>
		/// ICharacterStatePublicFloatChannelData?: 'CharacterStatePublicFloatChannelData' from Kingston.<br/>
		/// </remarks>
		public union ChannelDataUnion(IFloatChannelData?, IPublicFloatChannelRef, ICharacterStatePublicFloatChannelData?);

		/// <remarks>
		/// Action: 'Int32' in Casablanca, Incom, Walrus, 'EntryInputAction' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Incom, Walrus, -442021152 in Glacier, Kingston.<br/>
		/// </remarks>
		ActionUnion Action
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChannelData: 'FloatChannelData' in Casablanca, Incom, Walrus, 'PublicFloatChannelRef' in Glacier, 'CharacterStatePublicFloatChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		ChannelDataUnion ChannelData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
