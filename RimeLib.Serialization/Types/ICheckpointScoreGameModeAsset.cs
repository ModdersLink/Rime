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
	/// CheckpointScoreGameModeAsset, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface ICheckpointScoreGameModeAsset :
		ICheckpointGameModeAsset
	{
		/// <remarks>
		/// ProximitySplines: 'ProximitySplineData[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IProximitySplineData> ProximitySplines
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RivalScores: 'CheckpointScoreGameModeRivalLeaderboardSetupData[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<ICheckpointScoreGameModeRivalLeaderboardSetupData> RivalScores
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoringActions: 'CheckpointScoreGameModeScoringActionsAsset' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		ICheckpointScoreGameModeScoringActionsAsset? ScoringActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
