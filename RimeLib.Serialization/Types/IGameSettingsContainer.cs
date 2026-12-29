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
	/// GameSettingsContainer, declared in Casablanca, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Walrus.<br/>
	/// </remarks>
	public interface IGameSettingsContainer :
		ITreeBase
	{
		/// <remarks>
		/// GameSettings: 'GameSettingNode[]' in Casablanca, Walrus.<br/>
		/// Flags: none in Casablanca, Walrus.<br/>
		/// </remarks>
		IList<IGameSettingNode?> GameSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SyncData: 'GameSettingsSyncData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { GameSettings: null, BitsNeededForNativeValues: 0, BitsNeededForIndex: 0, BitsNeededForIndices: 0 } in Casablanca.<br/>
		/// </remarks>
		IGameSettingsSyncData SyncData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
