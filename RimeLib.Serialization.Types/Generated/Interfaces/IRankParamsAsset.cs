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

/// <summary>RankParamsAsset, in Havana, Venice, Warsaw.</summary>
public interface IRankParamsAsset : IAsset
{
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> LegendaryLevels { get; set; }
	RefArray<IRankLevelData> Ranks { get; set; }
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> SkillMatchRanks { get; set; }
}
