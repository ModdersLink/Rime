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

/// <summary>TabletCommanderRankLevelData, in Warsaw.</summary>
public interface ITabletCommanderRankLevelData : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	byte RankNumber { get; set; }
	/// <summary>In Warsaw.</summary>
	uint RankPointsNeeded { get; set; }
}
