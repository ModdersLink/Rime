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
	/// TakeoverGameModeScoringActionsAsset, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface ITakeoverGameModeScoringActionsAsset :
		ICheckpointScoreGameModeScoringActionsAsset
	{
		/// <remarks>
		/// CheckpointScorerName: 'CString' in Excalibur.<br/>
		/// Flags: LayoutImmutable in Excalibur.<br/>
		/// Default: "" in Excalibur.<br/>
		/// </remarks>
		string CheckpointScorerName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ComboBonusScores: 'CheckpointScoreGameModeComboScoreBonus[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<ICheckpointScoreGameModeComboScoreBonus> ComboBonusScores
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultCheckpointScore: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 100.0 in Excalibur.<br/>
		/// </remarks>
		float DefaultCheckpointScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ComboDecayTime: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 1.0 in Excalibur.<br/>
		/// </remarks>
		float ComboDecayTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckpointPointLossPerSecond: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 1.0 in Excalibur.<br/>
		/// </remarks>
		float CheckpointPointLossPerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
