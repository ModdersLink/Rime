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
	/// GameModeSuggestionEntityData, declared in Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Whiteshark.<br/>
	/// </remarks>
	public interface IGameModeSuggestionEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0 in Whiteshark.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Strategies: 'GameModePickStrategy[]' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// </remarks>
		IList<IGameModePickStrategy?> Strategies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameModes: 'GameModesListInformationAsset' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// </remarks>
		IGameModesListInformationAsset? GameModes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockedMode1: 'Int32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: -1 in Whiteshark.<br/>
		/// </remarks>
		int BlockedMode1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockedMode2: 'Int32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: -1 in Whiteshark.<br/>
		/// </remarks>
		int BlockedMode2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HashSeed: 'UInt32' in Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Whiteshark.<br/>
		/// Default: 0 in Whiteshark.<br/>
		/// </remarks>
		uint HashSeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatValuesInfo: 'GameModeStatValue[]' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// </remarks>
		IList<IGameModeStatValue> StatValuesInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
