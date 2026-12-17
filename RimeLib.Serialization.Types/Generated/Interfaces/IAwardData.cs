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

/// <summary>AwardData, in Havana, Venice, Warsaw.</summary>
public interface IAwardData : IAbstractAwardData
{
	bool ActiveOnCreation { get; set; }
	ScoringBucket Bucket { get; set; }
	string Code { get; set; }
	RefArray<ICriteriaData> Criteria { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool CriteriaVisibleWithoutLicense { get; set; }
	List<ICriteriaAward> Dependencies { get; set; }
	string Description { get; set; }
	/// <summary>In Havana.</summary>
	string EORDescriptionSid { get; set; }
	/// <summary>In Havana.</summary>
	bool Export { get; set; }
	RefArray<IAwardData> FilteredChildAwards { get; set; }
	/// <summary>In Warsaw.</summary>
	bool ForceShowInLicensesTab { get; set; }
	AwardGroup Group { get; set; }
	/// <summary>In Warsaw.</summary>
	bool HasSameUIMetaDataForMultipleUnlocks { get; set; }
	/// <summary>In Warsaw.</summary>
	bool HideIfDependenciesNotFulfilled { get; set; }
	/// <summary>In Havana.</summary>
	string ImageAlternateSmallName { get; set; }
	string ImageFancyName { get; set; }
	string ImageName { get; set; }
	string ImageSmallName { get; set; }
	AwardKitAssociation KitAssociation { get; set; }
	/// <summary>In Havana.</summary>
	bool LegendaryClone { get; set; }
	List<string> Licenses { get; set; }
	uint MaxRepetitions { get; set; }
	StatsMultiplicity Multiplicity { get; set; }
	string NameSid { get; set; }
	CtrRef<IAwardData> ParentAward { get; set; }
	/// <summary>In Havana.</summary>
	uint Priority { get; set; }
	AwardType Repeat { get; set; }
	/// <summary>In Havana.</summary>
	bool RewardVisible { get; set; }
	float Score { get; set; }
	string SoundName { get; set; }
	CtrRef<ICriteriaGateList> UnlockGates { get; set; }
	List<IBasicUnlockInfo> UnlockInfos { get; set; }
	bool Visible { get; set; }
	/// <summary>In Warsaw.</summary>
	bool VisibleAsDependecy { get; set; }
	/// <summary>In Warsaw.</summary>
	bool VisibleForcedWhenAwarded { get; set; }
}
