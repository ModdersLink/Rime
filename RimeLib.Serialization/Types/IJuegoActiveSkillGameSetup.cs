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
	/// JuegoActiveSkillGameSetup, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IJuegoActiveSkillGameSetup :
		IDataContainer
	{
		/// <remarks>
		/// ModeDescription: 'JuegoSkillGameModeDescription' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IJuegoSkillGameModeDescription? ModeDescription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Category: 'JuegoSkillGameCategory' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IJuegoSkillGameCategory? Category
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Level: 'JuegoSkillGameLevel' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IJuegoSkillGameLevel? Level
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoringSetup: 'JuegoScoringData' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { PropPropCollisionScoring: { Value: { Min: 0.0, Max: 1.0 }, Score: { Min: 0.0, Max: 1.0 } }, AccuracyModifier: { Value: { Min: 0.0, Max: 1.0 }, Score: { Min: 0.0, Max: 1.0 } }, NumTriesScore: { Value: { Min: 0.0, Max: 1.0 }, Score: { Min: 0.0, Max: 1.0 } }, TimerScore: { Value: { Min: 0.0, Max: 1.0 }, Score: { Min: 0.0, Max: 1.0 } }, MagnitudeModifier: { Value: { Min: 0.0, Max: 1.0 }, Score: { Min: 0.0, Max: 1.0 } }, EnablePropScoring: true } in FC26.<br/>
		/// </remarks>
		IJuegoScoringData ScoringSetup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoopControl: 'JuegoLoopControl' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { EnabledData: 0, TimeLimitTicks: 0, FieldFlagChanged0: 0, MaxRestarts: 0 } in FC26.<br/>
		/// </remarks>
		IJuegoLoopControl LoopControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinScore: 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 1000 in FC26.<br/>
		/// </remarks>
		int MinScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillGameId: 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		int SkillGameId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProScore: 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 1500 in FC26.<br/>
		/// </remarks>
		int ProScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LegendaryScore: 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 2000 in FC26.<br/>
		/// </remarks>
		int LegendaryScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WorldClassScore: 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 1750 in FC26.<br/>
		/// </remarks>
		int WorldClassScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SemiProScore: 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 1250 in FC26.<br/>
		/// </remarks>
		int SemiProScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxScore: 'Int32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 1500 in FC26.<br/>
		/// </remarks>
		int MaxScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccessibleControlsCompatible: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool AccessibleControlsCompatible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseInPMA: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool UseInPMA
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UEFASkillGame: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool UEFASkillGame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
