///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>PlayerTypeProfile, in Havana, Venice, Warsaw.</summary>
public interface IPlayerTypeProfile : IAsset
{
	CtrRef<IAwardDataTree> Awards { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IBattlepackAsset> Battlepacks { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> CuratedUnlocks { get; set; }
	CtrRef<IDogTagsAsset> DogTags { get; set; }
	/// <summary>In Venice.</summary>
	IEloParameters EloParams { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> GunBenchSlotUnlocks { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Inventory { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Investigations { get; set; }
	List<string> OrderedUnlockNames { get; set; }
	CtrRef<IRankParamsAsset> RankParams { get; set; }
	CtrRef<IScoringData> Scoring { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<ISkillLevelParameters> SkillLevelParams { get; set; }
	CtrRef<IStatSpamSettings> SpamSettings { get; set; }
	CtrRef<IStaticUnlockList> StaticUnlocks { get; set; }
	CtrRef<IPersistenceData> Values { get; set; }
}
