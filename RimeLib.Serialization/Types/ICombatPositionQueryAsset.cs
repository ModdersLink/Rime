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
	/// CombatPositionQueryAsset, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface ICombatPositionQueryAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// SelectionData: 'CombatPositionSelectionData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Scores: null, MaxBatchScoringScorerCumulativeScore: 0.0, SearchCenter: 1, FirstBatchScoringScorerIndex: 0, SearchDistance: 20.0, AddPositionCandidateAtTargetPos: false, AddPositionCandidateAtCharacterPos: false } in Beyond.<br/>
		/// </remarks>
		ICombatPositionSelectionData SelectionData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ValidationData: 'CombatPositionValidationData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Items: null, ReachedPositionMaxDist: 1.0 } in Beyond.<br/>
		/// </remarks>
		ICombatPositionValidationData ValidationData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Hash: 'UInt32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		uint Hash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
