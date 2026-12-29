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
	/// ScenarioTuning, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IScenarioTuning :
		IAsset
	{
		/// <remarks>
		/// MajorsAndPCSelections: 'HoleSet[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IHoleSet> MajorsAndPCSelections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Round4Selections: 'HoleSet[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IHoleSet> Round4Selections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Round1Goals: 'ScenarioDifficultyAndReward[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IScenarioDifficultyAndReward> Round1Goals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EarlyRoundHoleSelections: 'HoleSet[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IHoleSet> EarlyRoundHoleSelections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaintainRank_InScenarioActions: 'CString[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<string> MaintainRank_InScenarioActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Ok_PreScenarioSituations: 'CString[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<string> Ok_PreScenarioSituations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Round3Goals: 'ScenarioDifficultyAndReward[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IScenarioDifficultyAndReward> Round3Goals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VeryGood_PreScenarioSituations: 'CString[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<string> VeryGood_PreScenarioSituations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Bad_PreScenarioSituations: 'CString[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<string> Bad_PreScenarioSituations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Negative_PreScenarioActions: 'CString[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<string> Negative_PreScenarioActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Round4Goals: 'ScenarioDifficultyAndReward[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IScenarioDifficultyAndReward> Round4Goals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Round2Goals: 'ScenarioDifficultyAndReward[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IScenarioDifficultyAndReward> Round2Goals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoSim_PreScenarioActions: 'CString[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<string> NoSim_PreScenarioActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GainRank_InScenarioActions: 'CString[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<string> GainRank_InScenarioActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Positive_PreScenarioActions: 'CString[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<string> Positive_PreScenarioActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NoSim_PreScenarioSituations: 'CString[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<string> NoSim_PreScenarioSituations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Good_PreScenarioSituations: 'CString[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<string> Good_PreScenarioSituations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExpectedScorePar4: 'ExpectedScore' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Ovr_90to100: 0.0, Ovr_80to90: 0.0, Ovr_50to60: 0.0, Ovr_60to70: 0.0, Ovr_70to80: 0.0 } in Talladega.<br/>
		/// </remarks>
		IExpectedScore ExpectedScorePar4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExpectedScorePar5: 'ExpectedScore' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Ovr_90to100: 0.0, Ovr_80to90: 0.0, Ovr_50to60: 0.0, Ovr_60to70: 0.0, Ovr_70to80: 0.0 } in Talladega.<br/>
		/// </remarks>
		IExpectedScore ExpectedScorePar5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExpectedScorePar3: 'ExpectedScore' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Ovr_90to100: 0.0, Ovr_80to90: 0.0, Ovr_50to60: 0.0, Ovr_60to70: 0.0, Ovr_70to80: 0.0 } in Talladega.<br/>
		/// </remarks>
		IExpectedScore ExpectedScorePar3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExtraMultiplierFor100Golfer: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0.0 in Talladega.<br/>
		/// </remarks>
		float ExtraMultiplierFor100Golfer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
