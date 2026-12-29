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
	/// KeyValueMapWriterEntityData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IKeyValueMapWriterEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of KeyValueMapWriterEntityData.Key, which differs between games.
		/// </summary>
		/// <remarks>
		/// IGameModeId?: 'GameModeId' from Genesis.<br/>
		/// IGameplayTag?: 'GameplayTag' from Roboto.<br/>
		/// </remarks>
		public union KeyUnion(IGameModeId?, IGameplayTag?);

		/// <summary>
		/// The type of KeyValueMapWriterEntityData.InputKey, which differs between games.
		/// </summary>
		/// <remarks>
		/// IGameModeId?: 'GameModeId' from Genesis.<br/>
		/// IGameplayTag?: 'GameplayTag' from Roboto.<br/>
		/// </remarks>
		public union InputKeyUnion(IGameModeId?, IGameplayTag?);

		/// <remarks>
		/// Realm: 'Realm' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 2 in Genesis, Roboto.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Key: 'GameModeId' in Genesis, 'GameplayTag' in Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		KeyUnion Key
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputKey: 'GameModeId' in Genesis, 'GameplayTag' in Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		InputKeyUnion InputKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseDynamicKey: 'Boolean' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: true in Genesis, Roboto.<br/>
		/// </remarks>
		bool UseDynamicKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateOnPropertyChanged: 'Boolean' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: false in Roboto.<br/>
		/// </remarks>
		bool UpdateOnPropertyChanged
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
