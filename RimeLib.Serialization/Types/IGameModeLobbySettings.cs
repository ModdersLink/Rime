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
	/// GameModeLobbySettings, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IGameModeLobbySettings :
		ISystemSettings
	{
		/// <remarks>
		/// LobbySettings: 'GameModeLobbyTypeWithSettings[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IGameModeLobbyTypeWithSettings> LobbySettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
