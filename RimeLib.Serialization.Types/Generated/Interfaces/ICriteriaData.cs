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

/// <summary>CriteriaData, in Havana, Venice, Warsaw.</summary>
public interface ICriteriaData : IDataContainer
{
	float CompletionValue { get; set; }
	bool CountEvents { get; set; }
	CriteriaType CriteriaType { get; set; }
	string DescriptionSid { get; set; }
	/// <summary>In Havana.</summary>
	bool Export { get; set; }
	CtrRef<ICriteriaGateList> GateList { get; set; }
	/// <summary>In Havana.</summary>
	bool LegendaryClone { get; set; }
	StatEvent Measuring { get; set; }
	RefArray<IStatsCategoryBaseData> OrParamsX { get; set; }
	CtrRef<IStatsCategoryBaseData> ParamX { get; set; }
	CtrRef<IStatsCategoryBaseData> ParamY { get; set; }
	float Scale { get; set; }
	float ScaleFactor { get; set; }
	/// <summary>In Havana.</summary>
	uint ScoringBucketValue { get; set; }
	bool ShouldHide { get; set; }
	bool ShouldSummarize { get; set; }
}
