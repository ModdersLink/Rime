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
	/// LeagueReplaySelectionEntityData, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden26.<br/>
	/// </remarks>
	public interface ILeagueReplaySelectionEntityData :
		IEntityData
	{
		/// <remarks>
		/// SelectedWeeklyRecapPlays: 'LeagueReplayPlaySelections' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// Default: { Selections: null, StarPlayerId: 0, SelectionType: 0, HasStarPlayer: false } in Madden26.<br/>
		/// </remarks>
		ILeagueReplayPlaySelections SelectedWeeklyRecapPlays
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedHalftimePlays: 'LeagueReplayPlaySelections' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// Default: { Selections: null, StarPlayerId: 0, SelectionType: 0, HasStarPlayer: false } in Madden26.<br/>
		/// </remarks>
		ILeagueReplayPlaySelections SelectedHalftimePlays
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
