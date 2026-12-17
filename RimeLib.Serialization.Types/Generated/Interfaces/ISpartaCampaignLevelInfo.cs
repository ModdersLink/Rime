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

/// <summary>SpartaCampaignLevelInfo, in Warsaw.</summary>
public interface ISpartaCampaignLevelInfo : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	int CompletedDifficulty { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IsUnlocked { get; set; }
	/// <summary>In Warsaw.</summary>
	string Name { get; set; }
	/// <summary>In Warsaw.</summary>
	string Path { get; set; }
	/// <summary>In Warsaw.</summary>
	uint SortIndex { get; set; }
	/// <summary>In Warsaw.</summary>
	ISpartaCampaignStatisticsInfo StatisticsInfo { get; set; }
}
