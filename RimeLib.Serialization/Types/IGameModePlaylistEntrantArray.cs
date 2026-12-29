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
	/// GameModePlaylistEntrantArray, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur.<br/>
	/// </remarks>
	public interface IGameModePlaylistEntrantArray
	{
		/// <remarks>
		/// VehicleSelectEntrantListByTeam: 'GameModePlaylistEntrantArrayByTeam' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { EntrantListTeam0: null, EntrantListTeam1: null, IsLocalPlayerOnRacerTeam: true } in Excalibur.<br/>
		/// </remarks>
		IGameModePlaylistEntrantArrayByTeam VehicleSelectEntrantListByTeam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntrantListByTeam: 'GameModePlaylistEntrantArrayByTeam' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { EntrantListTeam0: null, EntrantListTeam1: null, IsLocalPlayerOnRacerTeam: true } in Excalibur.<br/>
		/// </remarks>
		IGameModePlaylistEntrantArrayByTeam EntrantListByTeam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntrantList: 'GameModePlaylistEntrantInfo[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IGameModePlaylistEntrantInfo> EntrantList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleSelectEntrantList: 'GameModePlaylistEntrantInfo[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IGameModePlaylistEntrantInfo> VehicleSelectEntrantList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleSelectLocalEntrantIndex: 'Int32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		int VehicleSelectLocalEntrantIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
