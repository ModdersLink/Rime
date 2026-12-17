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

/// <summary>ScoringTypeData, in Havana, Venice, Warsaw.</summary>
public interface IScoringTypeData : IDataContainer
{
	float AdditionalValueMultiplier { get; set; }
	/// <summary>In Havana.</summary>
	bool AppendMoneyToNotification { get; set; }
	/// <summary>In Havana.</summary>
	int AudioId { get; set; }
	/// <summary>In Havana.</summary>
	string BackgroundTextureId { get; set; }
	ScoringBucket Bucket { get; set; }
	string DescriptionSid { get; set; }
	/// <summary>In Warsaw.</summary>
	bool DisplayStatValue { get; set; }
	/// <summary>In Havana.</summary>
	GCScoringType GCType { get; set; }
	float Limit { get; set; }
	StatEvent Measuring { get; set; }
	/// <summary>In Havana.</summary>
	bool OutputOnScoringWidget { get; set; }
	CtrRef<IStatsCategoryBaseData> ParamX { get; set; }
	CtrRef<IStatsCategoryBaseData> ParamY { get; set; }
	float Score { get; set; }
	bool ShowForTeam { get; set; }
	/// <summary>In Havana.</summary>
	string TextureId { get; set; }
	/// <summary>In Havana.</summary>
	int TransitionId { get; set; }
	ScoringVisibilityType VisibilityType { get; set; }
}
