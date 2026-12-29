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
	/// GameModeScoringSettingsAsset, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IGameModeScoringSettingsAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// InstantScorerMessageGroups: 'GameModeInstantScorerMessageGroupInfo[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IGameModeInstantScorerMessageGroupInfo> InstantScorerMessageGroups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BustedScorerName: 'CString' in Excalibur.<br/>
		/// Flags: LayoutImmutable in Excalibur.<br/>
		/// Default: "" in Excalibur.<br/>
		/// </remarks>
		string BustedScorerName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScorePercentagePenaltyFromBusting: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0.5 in Excalibur.<br/>
		/// </remarks>
		float ScorePercentagePenaltyFromBusting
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
	}
}
