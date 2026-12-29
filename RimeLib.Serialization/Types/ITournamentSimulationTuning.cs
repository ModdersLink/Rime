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
	/// TournamentSimulationTuning, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface ITournamentSimulationTuning :
		IAsset
	{
		/// <remarks>
		/// LatinCountries: 'CString[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<string> LatinCountries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// USCountries: 'CString[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<string> USCountries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Golfers: 'SimGolferAttributes[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<ISimGolferAttributes> Golfers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UKCountries: 'CString[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<string> UKCountries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AsiaCountries: 'CString[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<string> AsiaCountries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Courses: 'SimCourseAttributes[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<ISimCourseAttributes> Courses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConditionAdjustment: 'CourseConditionAdjustment' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Tournament: { ScoreAdjustment: 0.0, DrivingDistanceAdjustment: 0.0 }, Slow: { ScoreAdjustment: 0.0, DrivingDistanceAdjustment: 0.0 }, Average: { ScoreAdjustment: 0.0, DrivingDistanceAdjustment: 0.0 }, Fast: { ScoreAdjustment: 0.0, DrivingDistanceAdjustment: 0.0 } } in Talladega.<br/>
		/// </remarks>
		ICourseConditionAdjustment ConditionAdjustment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PuttDistance: 'NormalDistribution' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Max: 3, Average: 0.0, StandardDeviation: 1.0, Min: -3 } in Talladega.<br/>
		/// </remarks>
		INormalDistribution PuttDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProximityToHole: 'NormalDistribution' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Max: 3, Average: 0.0, StandardDeviation: 1.0, Min: -3 } in Talladega.<br/>
		/// </remarks>
		INormalDistribution ProximityToHole
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApproachYards: 'NormalDistribution' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Max: 3, Average: 0.0, StandardDeviation: 1.0, Min: -3 } in Talladega.<br/>
		/// </remarks>
		INormalDistribution ApproachYards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumPutts: 'NormalDistribution' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Max: 3, Average: 0.0, StandardDeviation: 1.0, Min: -3 } in Talladega.<br/>
		/// </remarks>
		INormalDistribution NumPutts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DrivingYards: 'NormalDistribution' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Max: 3, Average: 0.0, StandardDeviation: 1.0, Min: -3 } in Talladega.<br/>
		/// </remarks>
		INormalDistribution DrivingYards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HoleOutChance: 'BooleanDistribution' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Min: 0.01, Max: 0.3 } in Talladega.<br/>
		/// </remarks>
		IBooleanDistribution HoleOutChance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CloseApproachChance: 'BooleanDistribution' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Min: 0.01, Max: 0.3 } in Talladega.<br/>
		/// </remarks>
		IBooleanDistribution CloseApproachChance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FirChance: 'BooleanDistribution' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Min: 0.01, Max: 0.3 } in Talladega.<br/>
		/// </remarks>
		IBooleanDistribution FirChance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BurntEdgeChance: 'BooleanDistribution' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Min: 0.01, Max: 0.3 } in Talladega.<br/>
		/// </remarks>
		IBooleanDistribution BurntEdgeChance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SandSaveChance: 'BooleanDistribution' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Min: 0.01, Max: 0.3 } in Talladega.<br/>
		/// </remarks>
		IBooleanDistribution SandSaveChance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnderGirChance: 'BooleanDistribution' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Min: 0.01, Max: 0.3 } in Talladega.<br/>
		/// </remarks>
		IBooleanDistribution UnderGirChance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParSaveChance: 'BooleanDistribution' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Min: 0.01, Max: 0.3 } in Talladega.<br/>
		/// </remarks>
		IBooleanDistribution ParSaveChance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParSaveOpportunityChance: 'BooleanDistribution' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Min: 0.01, Max: 0.3 } in Talladega.<br/>
		/// </remarks>
		IBooleanDistribution ParSaveOpportunityChance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GirChance: 'BooleanDistribution' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Min: 0.01, Max: 0.3 } in Talladega.<br/>
		/// </remarks>
		IBooleanDistribution GirChance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SandSaveOpportunityChance: 'BooleanDistribution' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Min: 0.01, Max: 0.3 } in Talladega.<br/>
		/// </remarks>
		IBooleanDistribution SandSaveOpportunityChance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApproachChance: 'BooleanDistribution' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Min: 0.01, Max: 0.3 } in Talladega.<br/>
		/// </remarks>
		IBooleanDistribution ApproachChance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PinCollisionChance: 'BooleanDistribution' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Min: 0.01, Max: 0.3 } in Talladega.<br/>
		/// </remarks>
		IBooleanDistribution PinCollisionChance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PowerDecay: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 2 in Talladega.<br/>
		/// </remarks>
		int PowerDecay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UserGolferStandardDeviation: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0.01 in Talladega.<br/>
		/// </remarks>
		float UserGolferStandardDeviation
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
		/// MinSkillForDemotion: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 60 in Talladega.<br/>
		/// </remarks>
		int MinSkillForDemotion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillIncrease: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 2 in Talladega.<br/>
		/// </remarks>
		int SkillIncrease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillDecay: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 2 in Talladega.<br/>
		/// </remarks>
		int SkillDecay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UserMinGolferSkill: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		int UserMinGolferSkill
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindFactorDrivingDistance: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: -10.0 in Talladega.<br/>
		/// </remarks>
		float WindFactorDrivingDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GolferSkillAverageFactor: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0.02 in Talladega.<br/>
		/// </remarks>
		float GolferSkillAverageFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PowerIncrease: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 2 in Talladega.<br/>
		/// </remarks>
		int PowerIncrease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GolferSkillVarianceFactor: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0.01 in Talladega.<br/>
		/// </remarks>
		float GolferSkillVarianceFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GolferPowerDrivingDistanceAverageFactor: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 1.0 in Talladega.<br/>
		/// </remarks>
		float GolferPowerDrivingDistanceAverageFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHoleOutDistance: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		int MaxHoleOutDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindFactorScore: 'Float32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: -0.01 in Talladega.<br/>
		/// </remarks>
		float WindFactorScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YoungGolferAge: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 20 in Talladega.<br/>
		/// </remarks>
		int YoungGolferAge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinSkillForPromotion: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 70 in Talladega.<br/>
		/// </remarks>
		int MinSkillForPromotion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OldGolferAge: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 40 in Talladega.<br/>
		/// </remarks>
		int OldGolferAge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinHoleOutDistance: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		int MinHoleOutDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
