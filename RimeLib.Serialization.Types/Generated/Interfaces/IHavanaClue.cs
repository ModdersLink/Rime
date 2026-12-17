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

/// <summary>HavanaClue, in Havana.</summary>
public interface IHavanaClue : IDataContainerPolicyAsset
{
	/// <summary>In Havana.</summary>
	bool CanBeRescanned { get; set; }
	/// <summary>In Havana.</summary>
	ClueType ClueType { get; set; }
	/// <summary>In Havana.</summary>
	uint ClueVOId { get; set; }
	/// <summary>In Havana.</summary>
	string Code { get; set; }
	/// <summary>In Havana.</summary>
	string Description { get; set; }
	/// <summary>In Havana.</summary>
	int EpisodeFound { get; set; }
	/// <summary>In Havana.</summary>
	bool IsPartOfInvestigation { get; set; }
	/// <summary>In Havana.</summary>
	string LevelAreaID { get; set; }
	/// <summary>In Havana.</summary>
	string ScannerInfo { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> StatsCategory { get; set; }
	/// <summary>In Havana.</summary>
	string TextureId { get; set; }
	/// <summary>In Havana.</summary>
	string Title { get; set; }
}
