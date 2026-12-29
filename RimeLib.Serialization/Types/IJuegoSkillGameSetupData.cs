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
	/// JuegoSkillGameSetupData, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IJuegoSkillGameSetupData :
		IDataContainer
	{
		/// <remarks>
		/// SkillGameConfigs: 'JuegoSkillGameProperties[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IJuegoSkillGameProperties> SkillGameConfigs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParticipatingActorsData: 'UInt64' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		ulong ParticipatingActorsData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerPMAAttributes: 'JuegoPMAAttributesData[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IJuegoPMAAttributesData> PlayerPMAAttributes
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
		/// SkillGameHudElementsData: 'UInt32' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		uint SkillGameHudElementsData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
