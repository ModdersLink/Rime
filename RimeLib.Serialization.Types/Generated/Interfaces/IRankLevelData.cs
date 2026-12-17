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

/// <summary>RankLevelData, in Havana, Venice, Warsaw.</summary>
public interface IRankLevelData : IDataContainer
{
	string IconName { get; set; }
	string ImageName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> Licenses { get; set; }
	uint PointsNeeded { get; set; }
	string RankName { get; set; }
	int RankNumber { get; set; }
	string SoundName { get; set; }
	List<IBasicUnlockInfo> UnlockInfos { get; set; }
}
