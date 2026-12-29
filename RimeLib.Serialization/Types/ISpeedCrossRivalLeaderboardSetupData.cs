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
	/// SpeedCrossRivalLeaderboardSetupData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur.<br/>
	/// </remarks>
	public interface ISpeedCrossRivalLeaderboardSetupData
	{
		/// <remarks>
		/// Rival: 'RivalDefinition' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IRivalDefinition? Rival
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScorePerLap: 'SpeedCrossRivalLeaderboardScoreData[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<ISpeedCrossRivalLeaderboardScoreData> ScorePerLap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
