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
	/// SpeedCrossGameModeAsset, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface ISpeedCrossGameModeAsset :
		ICheckpointGameModeAsset
	{
		/// <remarks>
		/// RivalScores: 'SpeedCrossRivalLeaderboardSetupData[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<ISpeedCrossRivalLeaderboardSetupData> RivalScores
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoringActions: 'SpeedCrossScoringActionsAsset' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		ISpeedCrossScoringActionsAsset? ScoringActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
