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

/// <summary>TabletCommanderRankProgression, in Warsaw.</summary>
public interface ITabletCommanderRankProgression : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	uint CurrentGlobalScore { get; set; }
	/// <summary>In Warsaw.</summary>
	uint OriginalGlobalScore { get; set; }
	/// <summary>In Warsaw.</summary>
	List<ITabletCommanderRankLevelData> RankLevelData { get; set; }
	/// <summary>In Warsaw.</summary>
	float ScoreMultiplier { get; set; }
}
