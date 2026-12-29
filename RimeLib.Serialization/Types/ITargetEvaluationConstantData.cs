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
	/// TargetEvaluationConstantData, declared in PVZGW1, PVZGW2, PVZGW3, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2, PVZGW3, Venice.<br/>
	/// </remarks>
	public interface ITargetEvaluationConstantData :
		IAsset,
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of TargetEvaluationConstantData.TypePriorities, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IPriorityTypeList&gt;: 'PriorityTypeList[]' from PVZGW1.<br/>
		/// IList&lt;ITargetEvaluationTypePriorityData?&gt;: 'TargetEvaluationTypePriorityData[]' from PVZGW3.<br/>
		/// </remarks>
		public union TypePrioritiesUnion(IList<IPriorityTypeList>, IList<ITargetEvaluationTypePriorityData?>);

		/// <remarks>
		/// DefaultHumanTargetPreference: 'Float32' in PVZGW1, PVZGW2, PVZGW3, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3, Venice.<br/>
		/// Default: 1.1 in PVZGW1, PVZGW2, PVZGW3, Venice.<br/>
		/// </remarks>
		float DefaultHumanTargetPreference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetFlipFactorUsage: 'Float32' in PVZGW1, PVZGW2, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, Venice.<br/>
		/// Default: 1.0 in PVZGW1, PVZGW2, Venice.<br/>
		/// </remarks>
		float TargetFlipFactorUsage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RangePriorities: 'Float32[]' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IList<float> RangePriorities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TypePriorities: 'PriorityTypeList[]' in PVZGW1, 'TargetEvaluationTypePriorityData[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW1, PVZGW3.<br/>
		/// </remarks>
		TypePrioritiesUnion TypePriorities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RangeAggroMax: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 100.0 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float RangeAggroMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TypeAggroMax: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 10.0 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float TypeAggroMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceAggroMax: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 1.0 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float DistanceAggroMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverWeightAggroMultiplier: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 0.2 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float OverWeightAggroMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaintainCurrentTargetMultiplier: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 1.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float MaintainCurrentTargetMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnreachableAggroMultiplier: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 0.5 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float UnreachableAggroMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttackingPlayerAggroMultiplier: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 1.5 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float AttackingPlayerAggroMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TypeFilters: 'AITypeFilterWrapper[]' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IList<IAITypeFilterWrapper> TypeFilters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CapturingZoneAggroMultiplier: 'Float32' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 1.5 in PVZGW2.<br/>
		/// </remarks>
		float CapturingZoneAggroMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TacoHolderAggroMultiplier: 'Float32' in PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2.<br/>
		/// Default: 2.2 in PVZGW2.<br/>
		/// </remarks>
		float TacoHolderAggroMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FilterListOverride: 'AITypeFilterList' in PVZGW2.<br/>
		/// Flags: none in PVZGW2.<br/>
		/// </remarks>
		IAITypeFilterList? FilterListOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTargetRangeY: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -1.0 in PVZGW3.<br/>
		/// </remarks>
		float MaxTargetRangeY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AggroModifierNearPOIs: 'IncreaseAggroPointOfInterest[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IIncreaseAggroPointOfInterest> AggroModifierNearPOIs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AggroModifierInterestOwners: 'IncreaseAggroPointOfInterest[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IIncreaseAggroPointOfInterest> AggroModifierInterestOwners
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RestrictedAimAggroMultiplier: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.2 in PVZGW3.<br/>
		/// </remarks>
		float RestrictedAimAggroMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomTargetFlipMaxTime: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 5.0 in PVZGW3.<br/>
		/// </remarks>
		float RandomTargetFlipMaxTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomTargetFlipMinTime: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1.0 in PVZGW3.<br/>
		/// </remarks>
		float RandomTargetFlipMinTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTargetRangeXZ: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -1.0 in PVZGW3.<br/>
		/// </remarks>
		float MaxTargetRangeXZ
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RangeOfEqualValue: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1.0 in PVZGW3.<br/>
		/// </remarks>
		float RangeOfEqualValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTargetRange: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: -1.0 in PVZGW3.<br/>
		/// </remarks>
		float MaxTargetRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LostTimeStillSeen: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 4.0 in PVZGW3.<br/>
		/// </remarks>
		float LostTimeStillSeen
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxBattleStrength: 'Float32' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: 10.0 in Venice.<br/>
		/// </remarks>
		float MaxBattleStrength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OtherSquadAttackerFactorUsage: 'Float32' in Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Venice.<br/>
		/// Default: 1.0 in Venice.<br/>
		/// </remarks>
		float OtherSquadAttackerFactorUsage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
