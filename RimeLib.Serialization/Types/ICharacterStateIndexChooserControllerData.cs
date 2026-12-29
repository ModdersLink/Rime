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
	/// CharacterStateIndexChooserControllerData, declared in Casablanca, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICharacterStateIndexChooserControllerData :
		ICharacterStateBaseControllerData,
		I_type_0x3ae09172
	{
		/// <summary>
		/// The type of CharacterStateIndexChooserControllerData.IndexChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IIntChannelData?: 'IntChannelData' from Casablanca, Incom, Walrus.<br/>
		/// IPublicIntChannelRef: 'PublicIntChannelRef' from Kingston.<br/>
		/// </remarks>
		public union IndexChannelUnion(IIntChannelData?, IPublicIntChannelRef);

		/// <summary>
		/// The type of CharacterStateIndexChooserControllerData.SignalChooser, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISignalChooserData?: 'SignalChooserData' from Casablanca, Incom, Walrus.<br/>
		/// IMMSignalChooserData?: 'MMSignalChooserData' from Kingston.<br/>
		/// </remarks>
		public union SignalChooserUnion(ISignalChooserData?, IMMSignalChooserData?);

		/// <summary>
		/// The type of CharacterStateIndexChooserControllerData.RandomChooser, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRandomChooserData?: 'RandomChooserData' from Casablanca, Incom, Walrus.<br/>
		/// IMMRandomChooserData?: 'MMRandomChooserData' from Kingston.<br/>
		/// </remarks>
		public union RandomChooserUnion(IRandomChooserData?, IMMRandomChooserData?);

		/// <remarks>
		/// IndexChannel: 'IntChannelData' in Casablanca, Incom, Walrus, 'PublicIntChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		IndexChannelUnion IndexChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SignalChooser: 'SignalChooserData' in Casablanca, Incom, Walrus, 'MMSignalChooserData' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		SignalChooserUnion SignalChooser
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomChooser: 'RandomChooserData' in Casablanca, Incom, Walrus, 'MMRandomChooserData' in Kingston.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		RandomChooserUnion RandomChooser
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FloatChooser: 'FloatChooserData' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		IFloatChooserData? FloatChooser
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContextDataBaseChooser: 'ContextDatabaseChooserData' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		IContextDatabaseChooserData? ContextDataBaseChooser
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RechooseOnUpdate: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool RechooseOnUpdate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
